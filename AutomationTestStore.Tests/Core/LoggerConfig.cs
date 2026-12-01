using Serilog;

namespace AutomationTestStore.Tests.Core;

public static class LoggerConfig
{
    private const string Template =
        "{Timestamp:HH:mm:ss.fff} [{Level:u3}] [T{ThreadId}] [{Browser}] {Scenario} | {Message:lj}{NewLine}{Exception}";

    public static void Init()
    {
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Debug()
            .Enrich.With(new ThreadIdEnricher())
            .WriteTo.Console(outputTemplate: Template)
            .WriteTo.File(
                Path.Combine(AppContext.BaseDirectory, "logs", $"run-{DateTime.Now:yyyyMMdd-HHmmss}.log"),
                outputTemplate: Template)
            .CreateLogger();
    }

    private sealed class ThreadIdEnricher : Serilog.Core.ILogEventEnricher
    {
        public void Enrich(Serilog.Events.LogEvent logEvent, Serilog.Core.ILogEventPropertyFactory propertyFactory) =>
            logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty("ThreadId", Environment.CurrentManagedThreadId));
    }
}
