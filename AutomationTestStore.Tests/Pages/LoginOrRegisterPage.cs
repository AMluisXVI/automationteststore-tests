using OpenQA.Selenium;
using Serilog;

namespace AutomationTestStore.Tests.Pages;

public sealed class LoginOrRegisterPage : BasePage
{
    private const string NewCustomerContinueButton = "#accountFrm button[title='Continue']";

    public LoginOrRegisterPage(IWebDriver driver, ILogger log)
        : base(driver, log)
    {
    }

    public void ContinueAsNewCustomer()
    {
        Log.Information("Login page: click 'Continue' in 'I am a new customer'");
        Click(NewCustomerContinueButton);
    }
}
