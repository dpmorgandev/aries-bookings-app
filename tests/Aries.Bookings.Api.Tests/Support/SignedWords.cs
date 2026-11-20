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

    /// <summary>409 BOOK-1, <c>POST /api/bookings</c> and <c>PUT /api/bookings/{id}</c>.</summary>
    public const string ResourceAlreadyBookedTitle = "Resource already booked";

    /// <summary>409 BOOK-1, <c>POST /api/resources/{id}/blocks</c> with <c>cancelClashes: false</c>.</summary>
    public const string BlockClashTitle = "Bookings clash with the block";

    /// <summary>409 BOOK-4, <c>POST /api/bookings/{id}/cancellation</c> twice (fixture <c>already-cancelled-409</c>).</summary>
    public const string AlreadyCancelledTitle = "Booking already cancelled";

    /// <summary>409 BOOK-4: the detail for a second cancellation.</summary>
    public const string AlreadyCancelled = "This booking was already cancelled, so nothing changed.";

    /// <summary>422 BOOK-4: an admin cancels another user's booking without a reason.</summary>
    public const string CancelReasonNeeded = "A reason is needed to cancel someone else's booking. Add the reason and try again.";

    /// <summary>
    /// 409 BOOK-1: <paramref name="slot"/> is the clashing row's own slot in London time, UX-1 form
    /// (<c>14:00–15:00 on 24/11/2026</c>, or <c>24/11/2026 22:00–25/11/2026 02:00</c> across days; fixture <c>clash-409</c>).
    /// </summary>
    public static string BookingClash(string resource, string slot, int bufferMinutes) =>
        $"{resource} is booked {slot} (including a {bufferMinutes} min buffer). Pick another time or another room.";

    /// <summary>409 BOOK-1 block clash, one booking (fixture <c>block-res5</c>).</summary>
    public static string OneBookingClashesWithBlock(string resource) =>
        $"1 booking on {resource} clashes with this block. Cancel it with the block's reason, or pick another period.";

    /// <summary>409 BOOK-1 block clash, <paramref name="count"/> (2 or more) bookings.</summary>
    public static string BookingsClashWithBlock(int count, string resource) =>
        $"{count} bookings on {resource} clash with this block. Cancel them with the block's reason, or pick another period.";

    /// <summary>
    /// 409 RES-5, <c>PUT /api/bookings/{id}</c> on a block, active or cancelled (F4/8): <paramref name="resource"/> is the
    /// block's resource name. Title <see cref="Conflict"/>.
    /// </summary>
    public static string BlockNeverChanged(string resource) =>
        $"This is a block on {resource}, so it can't be changed. Cancel the block to lift it, then add a new block for the new period.";

    /// <summary>403 BOOK-4, another user's booking: <paramref name="verb"/> is <c>view</c>, <c>change</c> or <c>cancel</c>.</summary>
    public static string NotYourBooking(string verb) =>
        $"This booking belongs to someone else, so only its booker or an admin can {verb} it. Sign in as the booker, or as an Admin.";

    /// <summary>422 BOOK-2: the start is in the past. <paramref name="at"/> is London, <c>24/11/2026 14:10</c>.</summary>
    public static string StartPassed(string at) => $"The start {at} has already passed. Choose a start from now on.";

    /// <summary>422 BOOK-2: the end is not after the start. <paramref name="kind"/> is <c>booking</c> or <c>block</c>.</summary>
    public static string EndNotAfterStart(string kind, string end, string start) =>
        $"The {kind} ends at {end}, which is not after its start at {start}. Choose an end after the start.";

    /// <summary>422 BOOK-2: the start is off the 15-minute grid.</summary>
    public static string StartOffGrid(string at) =>
        $"The start {at} is not on the 15-minute grid. Choose a start at :00, :15, :30 or :45.";

    /// <summary>422 BOOK-2: the end is off the 15-minute grid (C2.8: "the same for <c>The end {at}</c>").</summary>
    public static string EndOffGrid(string at) =>
        $"The end {at} is not on the 15-minute grid. Choose an end at :00, :15, :30 or :45.";

    /// <summary>422 RES-2: a booking or block on a retired resource.</summary>
    public static string RetiredResource(string name) =>
        $"{name} is retired, so it can't be booked. Pick a resource that is still active.";

    /// <summary>422 RES-1 attribute: a type without features was given some.</summary>
    public static string HasNoFeatures(string type, string features) =>
        $"A {type} has no features, but {features} was given. Remove the features.";

    /// <summary>422 RES-1 attribute: a type with a plate was given none.</summary>
    public static string NeedsAPlate(string type) => $"A {type} needs a plate. Give its number plate.";

    /// <summary>422 RES-1 attribute: a type without a plate was given one.</summary>
    public static string HasNoPlate(string type, string plate) =>
        $"A {type} has no plate, but \"{plate}\" was given. Remove the plate.";

    /// <summary>422 with more than one violation (api-contract C2.4): the top-level <c>detail</c>.</summary>
    public static string RulesFailed(int count) => $"{count} rules failed.";

    /// <summary>422 CON-1 (api-contract C2.4's example; F5 dispatch, signed): the title.</summary>
    public const string BookingTooLongTitle = "Booking too long";

    /// <summary>422 CON-1: <paramref name="asked"/> and <paramref name="most"/> in whole hours.</summary>
    public static string BookingTooLong(int asked, string resource, int most) =>
        $"{asked} h asked; {resource} allows at most {most} h. Shorten the booking or pick another room.";

    /// <summary>422 CON-4: the title.</summary>
    public const string OutsideHoursTitle = "Outside booking hours";

    /// <summary>422 CON-4: <paramref name="window"/> as CON-10 words it (<c>Mon–Fri 08:00–19:00</c>), <paramref name="slot"/> in London time.</summary>
    public static string OutsideHours(string resource, string window, string slot) =>
        $"{resource} can be booked {window}; {slot} ends outside it. Move it inside those hours.";

    /// <summary>422 CON-6: the title.</summary>
    public const string DriversOnlyTitle = "Drivers only";

    /// <summary>422 CON-6: <paramref name="user"/> is the for user's name.</summary>
    public static string DriversOnly(string resource, string user) =>
        $"{resource} can be booked by drivers only, and {user} is not marked as a driver. Ask an admin to mark you as a driver, or book a room.";

    /// <summary>422 CON-2 (a booking's own notice and catering's, RES-4): the title.</summary>
    public const string TooLittleNoticeTitle = "Too little notice";

    /// <summary>422 CON-2, a booking's own notice: <paramref name="notice"/> and <paramref name="startsIn"/> in whole hours.</summary>
    public static string TooLittleNotice(string resource, int notice, int startsIn) =>
        $"{resource} needs {notice} h notice; this starts in {startsIn} h. Pick a later start.";

    /// <summary>422 CON-2, catering notice (RES-4): <paramref name="notice"/> and <paramref name="startsIn"/> in whole hours.</summary>
    public static string CateringTooLittleNotice(int notice, int startsIn) =>
        $"Catering needs {notice} h notice; this meeting starts in {startsIn} h. Remove the catering or move the meeting.";

    /// <summary>422 CON-3: the title.</summary>
    public const string TooFarAheadTitle = "Too far ahead";

    /// <summary>422 CON-3: <paramref name="date"/> is the start's London date, UX-1 form (<c>26/01/2027</c>).</summary>
    public static string TooFarAhead(string resource, int days, string date) =>
        $"{resource} can be booked up to {days} days ahead; {date} is further. Pick an earlier date.";

    /// <summary>422 CON-5, attendees or catering headcount: the title.</summary>
    public const string TooManyPeopleTitle = "Too many people";

    /// <summary>422 CON-5: <paramref name="people"/> is the attendees or the catering headcount asked for.</summary>
    public static string TooManyPeople(int people, string resource, int seats) =>
        $"{people} people asked; {resource} seats {seats}. Pick a larger room or invite fewer people.";

    /// <summary>422 CON-8: the title.</summary>
    public const string BookingLimitReachedTitle = "Booking limit reached";

    /// <summary>
    /// 422 CON-8: <paramref name="user"/> is the for user's name, <paramref name="type"/> the resource type's wire value
    /// (<c>Car</c>), as C2.8's RES-1 rows fill <c>{type}</c>.
    /// </summary>
    public static string BookingLimitReached(string user, int count, string type) =>
        $"{user} already has {count} future {type} bookings, the most allowed. Cancel one, or pick another day.";

    /// <summary>422 RES-4, a retired catering item (title <see cref="RuleNotMet"/>).</summary>
    public static string NoLongerOnTheMenu(string item) => $"{item} is no longer on the menu. Pick another item.";

    /// <summary>422 RES-4, catering on a booking that is not a room (title <see cref="RuleNotMet"/>): <paramref name="type"/> is the wire value (<c>Car</c>).</summary>
    public static string CateringNeedsARoom(string type) => $"Catering goes with a room booking, not a {type}. Remove the catering.";

    /// <summary>
    /// 409 CON-9, approving or rejecting a booking that is not pending (title <see cref="Conflict"/>):
    /// <paramref name="status"/> is the booking's C9 wire status in lower case (<c>active</c>, <c>cancelled</c>).
    /// </summary>
    public static string NotPending(string status) =>
        $"This booking is {status}, so it can't be approved or rejected. Only a pending booking can.";

    /// <summary>409 RES-4, <c>POST /api/catering-items/{id}/retirement</c> on a retired item (title <see cref="Conflict"/>).</summary>
    public static string ItemAlreadyRetired(string item) => $"{item} is already retired, so nothing changed.";
}
