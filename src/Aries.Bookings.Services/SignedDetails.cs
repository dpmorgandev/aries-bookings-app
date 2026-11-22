namespace Aries.Bookings.Services;

/// <summary>
/// Api-contract C2.8 "Signed words": the details the Services layer sends, word for word, with the request's own
/// values filled in. The domain's C2.8 details stay with the rule that raises them.
/// </summary>
internal static class SignedDetails
{
    /// <summary>403 USER-2, the release run (BOOK-7) by anyone but the system's own job.</summary>
    public const string SystemOnly = "Only the system's release job can run this. Nobody can release bookings by hand.";

    /// <summary>403 USER-3, a write by a deactivated user (C3.5).</summary>
    public const string DeactivatedActor =
        "Your account is deactivated, so it can't make changes. Sign in with an active account to continue.";

    /// <summary>403 USER-2, an admin-only read used by a Member (assistant C2.2): the words the REST route's role check gives, from the use case.</summary>
    public const string AdminOnly = "Your role can't use this. Sign in as an Admin to continue.";

    /// <summary>409 USER-1: <paramref name="requestEmail"/> is the request's email, trimmed, its case kept.</summary>
    public static string EmailAlreadyUsed(string requestEmail) =>
        $"{requestEmail.Trim()} is already used by another user. Enter a different email.";

    /// <summary>409 RES-1: <paramref name="requestName"/> is the request's name, trimmed, its case kept.</summary>
    public static string NameAlreadyUsed(string requestName) =>
        $"A resource called {requestName.Trim()} already exists. Choose another name.";

    /// <summary>422 USER-3, an admin's own deactivation (C8.2).</summary>
    public static string OwnDeactivation(string name) =>
        $"You can't deactivate your own account, {name}. Ask another admin to deactivate it.";

    /// <summary>422 USER-1, an admin's own change from Admin to Member (C8.2).</summary>
    public static string OwnDemotion(string name) =>
        $"You can't change your own role from Admin to Member, {name}. Ask another admin to change it.";
}
