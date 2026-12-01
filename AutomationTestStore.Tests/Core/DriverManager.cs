using OpenQA.Selenium;

namespace AutomationTestStore.Tests.Core;

/// <summary>
/// Singleton that owns the WebDriver. Each test thread gets its own driver (ThreadLocal),
/// so scenarios can run in parallel without sharing a browser.
/// </summary>
public sealed class DriverManager
{
    private static readonly Lazy<DriverManager> LazyInstance = new(() => new DriverManager());

    private readonly ThreadLocal<IWebDriver?> driver = new();

    private DriverManager()
    {
    }

    public static DriverManager Instance => LazyInstance.Value;

    public IWebDriver Driver =>
        driver.Value ?? throw new InvalidOperationException("Driver is not started on this thread. Call Start() first.");

    public void Start(BrowserType browser)
    {
        Quit();
        driver.Value = DriverFactory.Create(browser);
    }

    public void Quit()
    {
        try
        {
            driver.Value?.Quit();
        }
        finally
        {
            // A crashed browser makes Quit() throw; still forget it so the next scenario can start.
            driver.Value = null;
        }
    }
}
