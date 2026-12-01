using OpenQA.Selenium;
using Serilog;

namespace AutomationTestStore.Tests.Pages;

/// <summary>"Your account has been created!" page shown right after registration.</summary>
public sealed class AccountCreatedPage : BasePage
{
    private const string Heading = "h1.heading1";
    private const string ContinueButton = ".contentpanel a[title='Continue']";

    public AccountCreatedPage(IWebDriver driver, ILogger log)
        : base(driver, log)
    {
    }

    public string HeadingText => Find(Heading).Text.Trim();

    public void Continue()
    {
        Log.Information("Account created page: click 'Continue'");
        ClickAndWaitForReload(ContinueButton);
    }
}
