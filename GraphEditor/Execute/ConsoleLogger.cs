using Microsoft.Build.Framework;

public class ConsoleLogger : ILogger
    {
        public LoggerVerbosity Verbosity { get; set; } = LoggerVerbosity.Diagnostic;
        public string Parameters { get; set; }

        public void Initialize(IEventSource eventSource)
        {
            eventSource.ErrorRaised += (sender, e) =>
            {
                Console.WriteLine($"ERROR: {e.Message}");
            };
        }

        public void Shutdown()
        {
            // Optional cleanup
        }
    }
