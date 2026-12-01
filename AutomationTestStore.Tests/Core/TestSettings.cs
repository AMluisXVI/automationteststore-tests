using Microsoft.Extensions.Configuration;

namespace AutomationTestStore.Tests.Core;

/// <summary>Settings from appsettings.json, overridable by ATS_* environment variables (e.g. ATS_Headless=true).</summary>
public sealed class TestSettings
{
    private static readonly Lazy<TestSettings> LazyInstance = new(Load);

    public static TestSettings Instance => LazyInstance.Value;

    public string BaseUrl { get; init; } = string.Empty;

    public bool Headless { get; init; }

    public int ExplicitWaitSeconds { get; init; }

    public int PageLoadTimeoutSeconds { get; init; }

    private static TestSettings Load() =>
        new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json")
            .AddEnvironmentVariables("ATS_")
            .Build()
            .Get<TestSettings>()
        ?? throw new InvalidOperationException("appsettings.json could not be read.");
}
