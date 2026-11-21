using System.Net;
using Aries.Bookings.Api.Tests.Builders;
using Aries.Bookings.Api.Tests.Support;
using Aries.Bookings.Domain.Users;

namespace Aries.Bookings.Api.Tests.Constraints;

/// <summary>
/// CON-8 on real Postgres (architecture C7, Q14): the quota is counted inside the transaction after the for user's row
/// is locked, so two simultaneous creates that would each be the driver's last allowed car booking end as one 201 and
/// one 422 CON-8, never two 201s and never a 500.
/// </summary>
public sealed class QuotaConcurrencyTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const int Class = 67;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static Guid Id(int n) => BookingApi.Id(Class, n);

    private static DateTimeOffset Day(int day, int hour) => new(2026, 11, day, hour, 0, 0, TimeSpan.Zero);

    private async Task<TestResource> CarAsync(int n, string name, string plate)
    {
        await ConstraintRows.InsertSeedTypeDefaultsAsync(factory, Ct);
        var car = new TestResourceBuilder().WithId(Id(n)).WithName(name).AsCar(plate, 4).Build();
        await factory.InsertResourceAsync(car, Ct);
        return car;
    }

    private static Task<HttpResponseMessage> BookAsync(HttpClient client, Guid carId, string start, string end, string key) =>
        Http.PostAsync(client, "/api/bookings", BookingApi.CreateBodyWith(carId, start, end, 2, "Site visit"), Ct, key);

    [Fact]
    [Trait("Rule", "CON-8")]
    public async Task Two_simultaneous_creates_at_the_quota_edge_are_one_201_and_one_422_CON_8_and_no_500()
    {
        var driver = await factory.SignInAs(Role.Member, "driver");
        var first = await CarAsync(1, "Test Hatch 67", "TE67 HAT");
        var second = await CarAsync(2, "Test Estate 67", "TE67 EST");
        var third = await CarAsync(3, "Test Van 67", "TE67 VAN");
        await BookingRows.InsertAsync(
            factory, new TestBookingBuilder().WithId(Id(11)).OnResource(first.Id).From(Day(26, 10), Day(26, 12)).WithBuffer(30).For(driver.User.Id).Build(), Ct);

        var responses = await Task.WhenAll(
            BookAsync(driver.Client, second.Id, "2026-11-27T10:00:00Z", "2026-11-27T12:00:00Z", "f5-con8-race-a"),
            BookAsync(driver.Client, third.Id, "2026-11-30T10:00:00Z", "2026-11-30T12:00:00Z", "f5-con8-race-b"));

        Assert.DoesNotContain(responses, response => response.StatusCode == HttpStatusCode.InternalServerError);
        Assert.Equal(
            [HttpStatusCode.Created, HttpStatusCode.UnprocessableEntity],
            responses.Select(response => response.StatusCode).Order());
        var refused = Assert.Single(responses, response => response.StatusCode == HttpStatusCode.UnprocessableEntity);
        var problem = await Problem.AssertRuleAsync(refused, HttpStatusCode.UnprocessableEntity, "CON-8", Ct);
        Problem.AssertSingleViolation(
            problem, "CON-8", SignedWords.BookingLimitReachedTitle, SignedWords.BookingLimitReached(driver.User.Name, 2, "Car"));
        Assert.Equal(
            1,
            await BookingRows.CountOnResourceAsync(factory, second.Id, Ct) + await BookingRows.CountOnResourceAsync(factory, third.Id, Ct));
    }

    [Fact]
    [Trait("Rule", "CON-8")]
    public async Task A_driver_holding_two_future_car_bookings_is_refused_a_third_with_422_CON_8()
    {
        var driver = await factory.SignInAs(Role.Member, "driver");
        var first = await CarAsync(4, "Test Coupe 67", "TE67 CPE");
        var second = await CarAsync(5, "Test Pickup 67", "TE67 PIC");
        await BookingRows.InsertAsync(
            factory, new TestBookingBuilder().WithId(Id(12)).OnResource(first.Id).From(Day(26, 10), Day(26, 12)).WithBuffer(30).For(driver.User.Id).Build(), Ct);
        await BookingRows.InsertAsync(
            factory, new TestBookingBuilder().WithId(Id(13)).OnResource(second.Id).From(Day(27, 10), Day(27, 12)).WithBuffer(30).For(driver.User.Id).Build(), Ct);

        var response = await BookAsync(driver.Client, first.Id, "2026-11-30T10:00:00Z", "2026-11-30T12:00:00Z", "f5-con8-third");

        var problem = await Problem.AssertRuleAsync(response, HttpStatusCode.UnprocessableEntity, "CON-8", Ct);
        Problem.AssertSingleViolation(
            problem, "CON-8", SignedWords.BookingLimitReachedTitle, SignedWords.BookingLimitReached(driver.User.Name, 2, "Car"));
        Assert.Equal(1, await BookingRows.CountOnResourceAsync(factory, first.Id, Ct));
    }

    [Fact]
    [Trait("Rule", "CON-8")]
    public async Task A_past_car_booking_does_not_count_and_the_second_future_one_is_201()
    {
        var driver = await factory.SignInAs(Role.Member, "driver");
        var car = await CarAsync(6, "Test Roadster 67", "TE67 RDS");
        await BookingRows.InsertAsync(
            factory,
            new TestBookingBuilder().WithId(Id(14)).OnResource(car.Id).From(Day(23, 10), Day(23, 12)).WithBuffer(30).For(driver.User.Id).Build(),
            Ct);
        await BookingRows.InsertAsync(
            factory, new TestBookingBuilder().WithId(Id(15)).OnResource(car.Id).From(Day(26, 10), Day(26, 12)).WithBuffer(30).For(driver.User.Id).Build(), Ct);

        var response = await BookAsync(driver.Client, car.Id, "2026-11-30T10:00:00Z", "2026-11-30T12:00:00Z", "f5-con8-past");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }
}
