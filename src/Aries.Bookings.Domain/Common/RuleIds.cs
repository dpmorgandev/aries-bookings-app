namespace Aries.Bookings.Domain.Common;

public static class RuleIds
{
    public const string User1 = "USER-1";
    public const string User2 = "USER-2";
    public const string User3 = "USER-3";
    public const string Res1 = "RES-1";
    public const string Res2 = "RES-2";
    public const string Res3 = "RES-3";
    public const string Res4 = "RES-4";
    public const string Res5 = "RES-5";
    public const string Con1 = "CON-1";
    public const string Con2 = "CON-2";
    public const string Con3 = "CON-3";
    public const string Con4 = "CON-4";
    public const string Con5 = "CON-5";
    public const string Con6 = "CON-6";
    public const string Con7 = "CON-7";
    public const string Con8 = "CON-8";
    public const string Con9 = "CON-9";
    public const string Con10 = "CON-10";
    public const string Con11 = "CON-11";
    public const string Book1 = "BOOK-1";
    public const string Book2 = "BOOK-2";
    public const string Book3 = "BOOK-3";
    public const string Book4 = "BOOK-4";
    public const string Book5 = "BOOK-5";
    public const string Book6 = "BOOK-6";
    public const string Book7 = "BOOK-7";
    public const string Book8 = "BOOK-8";
    public const string Book9 = "BOOK-9";
    public const string Book10 = "BOOK-10";
    public const string Util1 = "UTIL-1";
    public const string Util2 = "UTIL-2";
    public const string Util3 = "UTIL-3";
    public const string Util4 = "UTIL-4";
    public const string Agent1 = "AGENT-1";
    public const string Agent2 = "AGENT-2";
    public const string Agent3 = "AGENT-3";
    public const string Agent4 = "AGENT-4";
    public const string Agent5 = "AGENT-5";
    public const string Agent6 = "AGENT-6";
    public const string Agent7 = "AGENT-7";
    public const string Audit1 = "AUDIT-1";
    public const string Audit2 = "AUDIT-2";
    public const string Audit3 = "AUDIT-3";
    public const string Audit4 = "AUDIT-4";
    public const string Ux1 = "UX-1";
    public const string Ux2 = "UX-2";
    public const string Ux3 = "UX-3";
    public const string A11y1 = "A11Y-1";
    public const string Api1 = "API-1";
    public const string Api2 = "API-2";
    public const string Api3 = "API-3";
    public const string Api4 = "API-4";
    public const string Api5 = "API-5";
    public const string Data1 = "DATA-1";
    public const string Data2 = "DATA-2";
    public const string Hand1 = "HAND-1";
    public const string Hand2 = "HAND-2";
    public const string Hand3 = "HAND-3";
    public const string Hand5 = "HAND-5";
    public const string Hand4 = "HAND-4";
    public const string Out1 = "OUT-1";
    public const string Out2 = "OUT-2";
    public const string Out3 = "OUT-3";
    public const string Out4 = "OUT-4";
    public const string Out5 = "OUT-5";

    /// <summary>Every rule ID of the brief, in document order; violations sort by it.</summary>
    public static IReadOnlyList<string> Order { get; } =
    [
        User1,
        User2,
        User3,
        Res1,
        Res2,
        Res3,
        Res4,
        Res5,
        Con1,
        Con2,
        Con3,
        Con4,
        Con5,
        Con6,
        Con7,
        Con8,
        Con9,
        Con10,
        Con11,
        Book1,
        Book2,
        Book3,
        Book4,
        Book5,
        Book6,
        Book7,
        Book8,
        Book9,
        Book10,
        Util1,
        Util2,
        Util3,
        Util4,
        Agent1,
        Agent2,
        Agent3,
        Agent4,
        Agent5,
        Agent6,
        Agent7,
        Audit1,
        Audit2,
        Audit3,
        Audit4,
        Ux1,
        Ux2,
        Ux3,
        A11y1,
        Api1,
        Api2,
        Api3,
        Api4,
        Api5,
        Data1,
        Data2,
        Hand1,
        Hand2,
        Hand3,
        Hand5,
        Hand4,
        Out1,
        Out2,
        Out3,
        Out4,
        Out5,
    ];

    private static readonly Dictionary<string, int> Positions =
        Order.Select((ruleId, position) => (ruleId, position)).ToDictionary(pair => pair.ruleId, pair => pair.position, StringComparer.Ordinal);

    internal static int PositionOf(string ruleId) =>
        Positions.TryGetValue(ruleId, out var position) ? position : int.MaxValue;
}
