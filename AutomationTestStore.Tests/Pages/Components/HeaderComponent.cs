using OpenQA.Selenium;
using Serilog;

namespace AutomationTestStore.Tests.Pages.Components;

/// <summary>Page header, present on every page of the store.</summary>
public sealed class HeaderComponent : BasePage
{
    private const string CustomerMenu = "#customer_menu_top";
    private const string LoginOrRegisterLink = "#customer_menu_top a[href*='account/login']";
    private const string SpecialsLink = "#main_menu_top a.menu_specials";

    public HeaderComponent(IWebDriver driver, ILogger log)
        : base(driver, log)
    {
    }

    public string CustomerMenuText => Find(CustomerMenu).Text.Trim();

    public void OpenLoginOrRegister()
    {
        Log.Information("Header: open 'Login or register'");
        Click(LoginOrRegisterLink);
    }

    public void OpenSpecials()
    {
        Log.Information("Header: open 'Specials'");
        Click(SpecialsLink);
    }
}
