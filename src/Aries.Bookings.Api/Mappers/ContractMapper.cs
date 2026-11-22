using Aries.Bookings.Api.Auth;
using Aries.Bookings.Api.Contracts;
using Aries.Bookings.Domain.Resources;
using Aries.Bookings.Domain.Users;
using Aries.Bookings.Services;
using Riok.Mapperly.Abstractions;

namespace Aries.Bookings.Api.Mappers;

/// <summary>Domain ↔ contract. Responses are the contract records only, never an entity (api-contract C9).</summary>
[Mapper]
internal static partial class ContractMapper
{
    [MapProperty(nameof(User.IsActive), nameof(UserResponse.Active))]
    [MapPropertyFromSource(nameof(UserResponse.IsDriver), Use = nameof(IsDriver))]
    public static partial UserResponse ToResponse(User user);

    public static DemoAccountResponse ToDemoAccount(User user) => new(user.Id, user.Name, user.Role.ToString());

    [MapProperty(nameof(Resource.TypeCode), nameof(ResourceResponse.Type))]
    [MapProperty(nameof(Resource.IsRetired), nameof(ResourceResponse.Retired))]
    [MapPropertyFromSource(nameof(ResourceResponse.Features), Use = nameof(FeaturesOf))]
    public static partial ResourceResponse ToResponse(Resource resource);

    public static SessionResponse ToResponse(IssuedToken token, User user) => new(token.AccessToken, token.ExpiresAt, ToResponse(user));

    public static PageResponse<ResourceResponse> ToResponse(Page<Resource> page) =>
        new([.. page.Items.Select(ToResponse)], page.PageNumber, page.PageSize, page.TotalCount);

    public static PageResponse<UserResponse> ToResponse(Page<User> page) =>
        new([.. page.Items.Select(ToResponse)], page.PageNumber, page.PageSize, page.TotalCount);

    public static ResourceRetirementResponse ToResponse(ResourceRetirement retirement) =>
        new(ToResponse(retirement.Resource), [.. retirement.AffectedBookings.Select(BookingContractMapper.ToResponse)]);

    public static UserDetails ToDetails(UserRequest request) =>
        new(request.Name, request.Email, ToDomain(request.Role!.Value), request.IsDriver);

    public static UserQuery ToQuery(string? search, string? role, bool? active, int page, int pageSize) =>
        new(search, role is null ? null : Enum.Parse<Role>(role), active, page, pageSize);

    public static string TypeCodeOf(CreateResourceRequest request) => request.Type!.Value.ToString();

    public static ResourceDetails ToDetails(CreateResourceRequest request) =>
        new(request.Name, request.Location, request.Description, request.Seats, FeatureSet(request.Features), request.Plate);

    public static ResourceDetails ToDetails(UpdateResourceRequest request) =>
        new(request.Name, request.Location, request.Description, request.Seats, FeatureSet(request.Features), request.Plate);

    [MapEnum(EnumMappingStrategy.ByName)]
    private static partial Role ToDomain(UserRole role);

    [MapEnum(EnumMappingStrategy.ByName)]
    private static partial RoomFeature ToDomain(ResourceFeature feature);

    private static HashSet<RoomFeature> FeatureSet(IReadOnlyList<ResourceFeature>? features) =>
        [.. (features ?? []).Select(ToDomain)];

    private static bool IsDriver(User user) => user.Flags.Contains(User.DriverFlag);

    /// <summary>A room's features as the resources route lists them (sorted); a car has none (api-contract C9).</summary>
    internal static IReadOnlyList<string>? FeaturesOf(Resource resource) =>
        resource.TypeCode == ResourceTypeCodes.Room ? [.. resource.Features.Order().Select(feature => feature.ToString())] : null;
}
