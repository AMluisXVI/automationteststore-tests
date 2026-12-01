using AutomationTestStore.Tests.Core;
using AutomationTestStore.Tests.Pages.Components;
using OpenQA.Selenium;
using Serilog;

namespace AutomationTestStore.Tests.Pages;

public sealed class HomePage : BasePage
{
    public HomePage(IWebDriver driver, ILogger log)
        : base(driver, log)
    {
        Header = new HeaderComponent(driver, log);
    }

    public HeaderComponent Header { get; }

    public void Open()
    {
        Log.Information("Open home page {Url}", TestSettings.Instance.BaseUrl);
        try
        {
            Driver.Navigate().GoToUrl(TestSettings.Instance.BaseUrl);
        }
        catch (WebDriverTimeoutException e)
        {
            // The public store sometimes answers in more than 30 s; one retry, then fail.
            Log.Warning("Home page load timed out ({Message}), retrying once", e.Message);
            Driver.Navigate().GoToUrl(TestSettings.Instance.BaseUrl);
        }
    }
}
