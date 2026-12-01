using OpenQA.Selenium;
using Serilog;

namespace AutomationTestStore.Tests.Pages;

public sealed class MyAccountPage : BasePage
{
    private const string Heading = "h1.heading1";

    public MyAccountPage(IWebDriver driver, ILogger log)
        : base(driver, log)
    {
    }

    public string HeadingText => Find(Heading).Text.Trim();

    public bool IsOpened => UrlContains("account/account");
}
