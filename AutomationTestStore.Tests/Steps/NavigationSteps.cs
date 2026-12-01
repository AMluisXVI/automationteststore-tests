using AutomationTestStore.Tests.Core;
using AutomationTestStore.Tests.Pages;
using Reqnroll;
using Serilog;

namespace AutomationTestStore.Tests.Steps;

[Binding]
public sealed class NavigationSteps
{
    private readonly HomePage homePage;
    private readonly LoginOrRegisterPage loginOrRegisterPage;

    public NavigationSteps(ILogger log)
    {
        var driver = DriverManager.Instance.Driver;
        homePage = new HomePage(driver, log);
        loginOrRegisterPage = new LoginOrRegisterPage(driver, log);
    }

    [Given("the store home page is opened")]
    public void GivenTheStoreHomePageIsOpened() => homePage.Open();

    [When("I open the {string} page from the header")]
    public void WhenIOpenThePageFromTheHeader(string pageName)
    {
        switch (pageName)
        {
            case "Login or register":
                homePage.Header.OpenLoginOrRegister();
                break;
            case "Specials":
                homePage.Header.OpenSpecials();
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(pageName), pageName, "Unknown header link.");
        }
    }

    [When("I continue as a new customer")]
    public void WhenIContinueAsANewCustomer() => loginOrRegisterPage.ContinueAsNewCustomer();
}
