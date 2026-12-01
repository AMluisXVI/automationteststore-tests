using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Firefox;

namespace AutomationTestStore.Tests.Core;

/// <summary>Factory Method: creates a configured WebDriver for the requested browser.</summary>
public static class DriverFactory
{
    static DriverFactory() =>
        // Let Selenium Manager pick the driver matching the installed browser, not a stale one on PATH.
        Environment.SetEnvironmentVariable("SE_SKIP_DRIVER_IN_PATH", "true");

    public static IWebDriver Create(BrowserType browser)
    {
        var settings = TestSettings.Instance;
        IWebDriver driver = browser switch
        {
            BrowserType.Chrome => new ChromeDriver(CreateChromeOptions(settings.Headless)),
            BrowserType.Firefox => new FirefoxDriver(CreateFirefoxOptions(settings.Headless)),
            _ => throw new ArgumentOutOfRangeException(nameof(browser), browser, "Unsupported browser.")
        };

        try
        {
            driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(settings.PageLoadTimeoutSeconds);
            if (!settings.Headless)
            {
                driver.Manage().Window.Maximize();
            }

            return driver;
        }
        catch
        {
            // Nobody else has the driver yet, so close the browser here.
            driver.Quit();
            throw;
        }
    }

    private static ChromeOptions CreateChromeOptions(bool headless)
    {
        var options = new ChromeOptions();
        options.AddArguments("--disable-notifications", "--no-first-run", "--window-size=1920,1080");
        if (headless)
        {
            options.AddArgument("--headless=new");
        }

        return options;
    }

    private static FirefoxOptions CreateFirefoxOptions(bool headless)
    {
        var options = new FirefoxOptions();
        options.AddArguments("--width=1920", "--height=1080");
        if (headless)
        {
            options.AddArgument("--headless");
        }

        return options;
    }
}
