using AutomationTestStore.Tests.Models;
using OpenQA.Selenium;
using Serilog;

namespace AutomationTestStore.Tests.Pages;

public sealed class RegisterPage : BasePage
{
    private const string FirstName = "#AccountFrm_firstname";
    private const string LastName = "#AccountFrm_lastname";
    private const string Email = "#AccountFrm_email";
    private const string Telephone = "#AccountFrm_telephone";
    private const string Address = "#AccountFrm_address_1";
    private const string City = "#AccountFrm_city";
    private const string Country = "#AccountFrm_country_id";
    private const string Region = "#AccountFrm_zone_id";
    private const string PostCode = "#AccountFrm_postcode";
    private const string LoginName = "#AccountFrm_loginname";
    private const string Password = "#AccountFrm_password";
    private const string ConfirmPassword = "#AccountFrm_confirm";
    private const string NoNewsletter = "#AccountFrm_newsletter0";
    private const string AgreeToPolicy = "#AccountFrm_agree";
    private const string ContinueButton = "#AccountFrm button[title='Continue']";
    private const string LoginNameError = ".form-group:has(#AccountFrm_loginname) .help-block";

    public RegisterPage(IWebDriver driver, ILogger log)
        : base(driver, log)
    {
    }

    public string LoginNameErrorText
    {
        get
        {
            // The field must be on screen: "no error" on any other page proves nothing.
            Find(LoginName);
            return FindAll(LoginNameError).FirstOrDefault()?.Text.Trim() ?? string.Empty;
        }
    }

    public void FillForm(UserData user)
    {
        Log.Information("Register page: fill form for login name {LoginName}", user.LoginName);
        Type(FirstName, user.FirstName);
        Type(LastName, user.LastName);
        Type(Email, user.Email);
        Type(Telephone, user.Telephone);
        Type(Address, user.Address);
        Type(City, user.City);
        SelectByText(Country, user.Country);
        SelectByText(Region, user.Region);
        Type(PostCode, user.PostCode);
        EnterLoginName(user.LoginName);
        Type(Password, user.Password);
        Type(ConfirmPassword, user.Password);
        Click(NoNewsletter);
        Click(AgreeToPolicy);
    }

    public void EnterLoginName(string loginName)
    {
        Log.Information("Register page: enter login name of {Length} characters", loginName.Length);
        Type(LoginName, loginName);
    }

    public void Submit()
    {
        Log.Information("Register page: click 'Continue'");
        ClickAndWaitForReload(ContinueButton);
    }
}
