using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;

namespace Aries.Bookings.Api.Tests.Support;

/// <summary>One captured log entry: its level, its category, its formatted message and the exception it carries.</summary>
public sealed record CapturedLogEntry(LogLevel Level, string Category, string Message, Exception? Exception);

/// <summary>Captures every log line the app writes (message and exception text), as a real sink would print it.</summary>
public sealed class CapturingLoggerProvider : ILoggerProvider
{
    private readonly ConcurrentQueue<string> lines = new();
    private readonly ConcurrentQueue<CapturedLogEntry> entries = new();

    public IReadOnlyList<string> Lines => [.. lines];

    /// <summary>The same entries, structured, in the order they were written.</summary>
    public IReadOnlyList<CapturedLogEntry> Entries => [.. entries];

    public ILogger CreateLogger(string categoryName) => new CapturingLogger(categoryName, lines, entries);

    public void Dispose()
    {
    }

    private sealed class CapturingLogger(string category, ConcurrentQueue<string> lines, ConcurrentQueue<CapturedLogEntry> entries) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state)
            where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => logLevel != LogLevel.None;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            var message = formatter(state, exception);
            lines.Enqueue($"{logLevel} {category}: {message} {exception}");
            entries.Enqueue(new CapturedLogEntry(logLevel, category, message, exception));
        }
    }
}
