namespace Aries.Bookings.Api.Tests.Support;

/// <summary>
/// Api-contract C2.8 "Signed words" (F3/10, F3/9; David, 2026-11-18): the exact <c>title</c> and <c>detail</c> of every
/// problem a screen shows or a web test mocks, with the request's own values filled in. Tests compare with
/// <see cref="Problem.AssertWords"/>, word for word.
/// </summary>
public static class SignedWords
{
    public const string RuleNotMet = "Rule not met";
    public const string Conflict = "Conflict";
    public const string NotAllowed = "Not allowed";

    /// <summary>409 USER-1, <c>POST</c>/<c>PUT /api/users</c>.</summary>
    public const string EmailAlreadyUsedTitle = "Email already used";

    /// <summary>409 RES-1, <c>POST</c>/<c>PUT /api/resources</c>.</summary>
    public const string NameAlreadyUsedTitle = "Name already used";

    /// <summary>403 USER-2, wrong role (C3.4): one sentence for every route.</summary>
    public const string WrongRole = "Your role can't use this route. Sign in as an Admin to continue.";

    /// <summary>403 USER-3, a write by a deactivated user (C3.5).</summary>
    public const string DeactivatedActor =
        "Your account is deactivated, so it can't make changes. Sign in with an active account to continue.";

    /// <summary>409 USER-1: <paramref name="requestEmail"/> is the request's email, trimmed (case kept).</summary>
    public static string EmailAlreadyUsed(string requestEmail) =>
        $"{requestEmail.Trim()} is already used by another user. Enter a different email.";

    /// <summary>409 RES-1: <paramref name="requestName"/> is the request's name, trimmed (case kept).</summary>
    public static string NameAlreadyUsed(string requestName) =>
        $"A resource called {requestName.Trim()} already exists. Choose another name.";

    /// <summary>409 USER-3, <c>POST /api/users/{id}/deactivation</c> on an inactive user.</summary>
    public static string AlreadyDeactivated(string name) =>
        $"{name} is already deactivated, so nothing changed. Pick an active user to deactivate.";

    /// <summary>422 USER-3, an admin's own deactivation (C8.2).</summary>
    public static string OwnDeactivation(string name) =>
        $"You can't deactivate your own account, {name}. Ask another admin to deactivate it.";

    /// <summary>422 USER-1, an admin's own change from Admin to Member (C8.2).</summary>
    public static string OwnDemotion(string name) =>
        $"You can't change your own role from Admin to Member, {name}. Ask another admin to change it.";

    /// <summary>409 RES-2, <c>POST /api/resources/{id}/retirement</c> on a retired resource.</summary>
    public static string AlreadyRetired(string name) =>
        $"{name} is already retired, so nothing changed. Pick a resource that is still active.";

    /// <summary>422 RES-1 attribute: a type without features was given some.</summary>
    public static string HasNoFeatures(string type, string features) =>
        $"A {type} has no features, but {features} was given. Remove the features.";

    /// <summary>422 RES-1 attribute: a type with a plate was given none.</summary>
    public static string NeedsAPlate(string type) => $"A {type} needs a plate. Give its number plate.";

    /// <summary>422 RES-1 attribute: a type without a plate was given one.</summary>
    public static string HasNoPlate(string type, string plate) =>
        $"A {type} has no plate, but \"{plate}\" was given. Remove the plate.";
}
