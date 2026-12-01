using AutomationTestStore.Tests.Core;
using AutomationTestStore.Tests.Models;
using AutomationTestStore.Tests.Pages;
using AutomationTestStore.Tests.Pages.Components;
using FluentAssertions;
using Reqnroll;
using Serilog;

namespace AutomationTestStore.Tests.Steps;

[Binding]
public sealed class RegistrationSteps
{
    private readonly ILogger log;
    private readonly RegisterPage registerPage;
    private readonly AccountCreatedPage accountCreatedPage;
    private readonly MyAccountPage myAccountPage;
    private readonly HeaderComponent header;

    private UserData? user;
    private int loginNameLength;

    public RegistrationSteps(ILogger log)
    {
        this.log = log;
        var driver = DriverManager.Instance.Driver;
        registerPage = new RegisterPage(driver, log);
        accountCreatedPage = new AccountCreatedPage(driver, log);
        myAccountPage = new MyAccountPage(driver, log);
        header = new HeaderComponent(driver, log);
    }

    private UserData User => user ?? throw new InvalidOperationException("No user was registered in this scenario.");

    [When("I register with the {string} test data")]
    public void WhenIRegisterWithTheTestData(string userKey)
    {
        user = TestDataProvider.NewUser(userKey);
        registerPage.FillForm(User);
        registerPage.Submit();
    }

    [Then("the account is created")]
    public void ThenTheAccountIsCreated() =>
        accountCreatedPage.HeadingText.Should().ContainEquivalentOf("Your account has been created");

    [When("I continue to my account")]
    public void WhenIContinueToMyAccount() => accountCreatedPage.Continue();

    [When("I submit the registration form with all fields blank")]
    public void WhenISubmitTheRegistrationFormWithAllFieldsBlank() => registerPage.Submit();

    [When("I enter a login name for the {string} length case and submit the form")]
    public void WhenIEnterALoginNameForTheLengthCaseAndSubmitTheForm(string caseKey)
    {
        loginNameLength = TestDataProvider.LoginName.LengthFor(caseKey);
        registerPage.EnterLoginName(TestDataProvider.RandomAlphanumeric(loginNameLength));
        registerPage.Submit();
    }

    [Then("the {string} page is displayed and contains my username")]
    public void ThenThePageIsDisplayedAndContainsMyUsername(string expectedHeading)
    {
        myAccountPage.IsOpened.Should().BeTrue("the account page URL should be opened after registration");
        myAccountPage.HeadingText.Should().ContainEquivalentOf(expectedHeading);
        myAccountPage.HeadingText.Should().ContainEquivalentOf(User.FirstName, "the account page shows the customer's name");
        log.Information("My Account page shown: '{Heading}'", myAccountPage.HeadingText);
    }

    [Then("the page header contains {string} with my name")]
    public void ThenThePageHeaderContainsWithMyName(string greeting) =>
        header.CustomerMenuText.Should().Contain($"{greeting} {User.FirstName}");

    [Then("the login name length error is displayed")]
    public void ThenTheLoginNameLengthErrorIsDisplayed() =>
        registerPage.LoginNameErrorText.Should().Be(TestDataProvider.LoginName.ExpectedError);

    [Then("the login name length error is displayed only if that length is out of the valid range")]
    public void ThenTheLoginNameLengthErrorIsDisplayedOnlyIfOutOfRange()
    {
        var rules = TestDataProvider.LoginName;
        var error = registerPage.LoginNameErrorText;
        log.Information("Login name of {Length} characters -> error '{Error}'", loginNameLength, error);

        if (rules.IsValidLength(loginNameLength))
        {
            error.Should().NotBe(rules.ExpectedError, "{0} characters is inside the valid range", loginNameLength);
        }
        else
        {
            error.Should().Be(rules.ExpectedError, "{0} characters is outside the valid range", loginNameLength);
        }
    }
}
