using Aries.Bookings.Domain.Users;
using Aries.Bookings.Services.Ports;

namespace Aries.Bookings.Services.Tests.Fakes;

/// <summary>In-memory users. Email lookup is an exact match on the stored (normalised) email, as the database's.</summary>
public sealed class FakeUserRepository(params User[] users) : IUserRepository
{
    private readonly List<User> users = [.. users];

    public Task<User?> GetByIdAsync(Guid id, CancellationToken ct) =>
        Task.FromResult(users.SingleOrDefault(user => user.Id == id));

    public Task<User?> FindByEmailAsync(string normalisedEmail, CancellationToken ct) =>
        Task.FromResult(users.SingleOrDefault(user => string.Equals(user.Email, normalisedEmail, StringComparison.Ordinal)));
}
