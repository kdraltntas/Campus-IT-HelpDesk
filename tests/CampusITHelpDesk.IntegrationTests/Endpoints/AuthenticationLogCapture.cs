using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;

namespace CampusITHelpDesk.IntegrationTests.Endpoints;

internal sealed class AuthenticationLogCapture : ILoggerProvider
{
    public ConcurrentQueue<string> Messages { get; } = new();

    public ILogger CreateLogger(string categoryName)
    {
        return new CaptureLogger(Messages);
    }

    public void Dispose()
    {
    }

    private sealed class CaptureLogger(
        ConcurrentQueue<string> messages) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state)
            where TState : notnull
        {
            return null;
        }

        public bool IsEnabled(LogLevel logLevel)
        {
            return logLevel != LogLevel.None;
        }

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            if (!IsEnabled(logLevel))
            {
                return;
            }

            messages.Enqueue(formatter(state, exception));

            if (exception is not null)
            {
                messages.Enqueue(exception.ToString());
            }
        }
    }
}
