namespace Aries.Bookings.Api.Assistant;

/// <summary>Assistant C8: the model could not answer (no key, or OpenAI failed). It carries no detail, so no SDK text can reach a log or a response.</summary>
public sealed class AssistantUnavailableException : Exception
{
    public AssistantUnavailableException()
        : base("The assistant is unavailable.")
    {
    }
}
