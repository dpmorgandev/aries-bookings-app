using Aries.Bookings.Domain.Audit;
using Aries.Bookings.Domain.Users;
using Aries.Bookings.Services.Tests.Builders;
using Aries.Bookings.Services.Tests.Fakes;

namespace Aries.Bookings.Services.Tests.Resources;

public sealed class ResourceServiceTests
{
    private static readonly DateTimeOffset RetiredAt = new(2026, 11, 2, 12, 0, 0, TimeSpan.Zero);
    private static readonly Guid ActiveRoomId = new("0193b2c0-0000-7000-8000-000000000211");
    private static readonly Guid RetiredRoomId = new("0193b2c0-0000-7000-8000-000000000212");
    private static readonly Guid ActiveCarId = new("0193b2c0-0000-7000-8000-000000000213");

    private static readonly Actor Member = new(new Guid("0193b2c0-0000-7000-8000-000000000131"), Role.Member, Channel.Api, null);
    private static readonly Actor Admin = new(new Guid("0193b2c0-0000-7000-8000-000000000132"), Role.Admin, Channel.Api, null);

    private static ResourceService ServiceWithRoomsAndACar() => new(new FakeResourceRepository(
        new ResourceBuilder().WithId(ActiveRoomId).WithName("Larch").Build(),
        new ResourceBuilder().WithId(RetiredRoomId).WithName("Old Annexe").Retired(RetiredAt).Build(),
        new ResourceBuilder().WithId(ActiveCarId).WithName("Test Car 9").AsCar("TE57 CAR").Build()));

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Member_listing_resources_sees_the_active_ones()
    {
        var service = ServiceWithRoomsAndACar();

        var result = await service.ListAsync(Member, new ResourceQuery(null, null, false, 1, 25), TestContext.Current.CancellationToken);

        Assert.True(result.IsSuccess);
        Assert.Equal([ActiveRoomId, ActiveCarId], result.Value.Items.Select(resource => resource.Id).Order().ToList());
        Assert.Equal(2, result.Value.TotalCount);
    }

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Member_asking_for_retired_resources_still_never_sees_them()
    {
        var service = ServiceWithRoomsAndACar();

        var result = await service.ListAsync(Member, new ResourceQuery(null, null, true, 1, 25), TestContext.Current.CancellationToken);

        Assert.True(result.IsSuccess);
        Assert.DoesNotContain(result.Value.Items, resource => resource.Id == RetiredRoomId);
        Assert.Equal(2, result.Value.TotalCount);
    }

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Admin_asking_for_retired_resources_sees_them()
    {
        var service = ServiceWithRoomsAndACar();

        var result = await service.ListAsync(Admin, new ResourceQuery(null, null, true, 1, 25), TestContext.Current.CancellationToken);

        Assert.True(result.IsSuccess);
        Assert.Contains(result.Value.Items, resource => resource.Id == RetiredRoomId);
        Assert.Equal(3, result.Value.TotalCount);
    }

    [Fact]
    [Trait("Rule", "USER-2")]
    public async Task Admin_not_asking_for_retired_resources_does_not_see_them()
    {
        var service = ServiceWithRoomsAndACar();

        var result = await service.ListAsync(Admin, new ResourceQuery(null, null, false, 1, 25), TestContext.Current.CancellationToken);

        Assert.True(result.IsSuccess);
        Assert.DoesNotContain(result.Value.Items, resource => resource.Id == RetiredRoomId);
    }

    [Fact]
    public async Task Type_filter_and_paging_reach_the_repository_unchanged()
    {
        var repository = new FakeResourceRepository(new ResourceBuilder().WithId(ActiveCarId).AsCar("TE57 CAR").Build());
        var service = new ResourceService(repository);

        var result = await service.ListAsync(Member, new ResourceQuery("Car", "Test floor 2", false, 2, 10), TestContext.Current.CancellationToken);

        Assert.True(result.IsSuccess);
        Assert.Equal(new ResourceQuery("Car", "Test floor 2", false, 2, 10), repository.LastQuery);
    }
}
