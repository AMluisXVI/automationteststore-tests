using AutomationTestStore.Tests.Core;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Serilog;

namespace AutomationTestStore.Tests.Pages;

/// <summary>Common waits and actions shared by all pages and components. All locators are CSS.</summary>
public abstract class BasePage
{
    protected BasePage(IWebDriver driver, ILogger log)
    {
        Driver = driver;
        Log = log;
        Wait = new WebDriverWait(driver, TimeSpan.FromSeconds(TestSettings.Instance.ExplicitWaitSeconds));
        Wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
    }

    protected IWebDriver Driver { get; }

    protected ILogger Log { get; }

    protected WebDriverWait Wait { get; }

    protected IWebElement Find(string css)
    {
        try
        {
            return Wait.Until(d => d.FindElements(By.CssSelector(css)).FirstOrDefault(e => e.Displayed))!;
        }
        catch (WebDriverTimeoutException e)
        {
            throw new WebDriverTimeoutException($"No visible element matches '{css}' on page '{PageTitle()}'.", e);
        }
    }

    // The title shows server errors such as "503 Service Unavailable"; a hung browser must not hide the original error.
    private string PageTitle()
    {
        try
        {
            return Driver.Title;
        }
        catch (WebDriverException)
        {
            return "unknown";
        }
    }

    protected IReadOnlyCollection<IWebElement> FindAll(string css) => Driver.FindElements(By.CssSelector(css));

    protected void Click(string css)
    {
        Log.Debug("Click {Css}", css);
        Wait.Until(_ =>
        {
            var element = Find(css);
            return element.Enabled ? element : null;
        })!.Click();
    }

    /// <summary>Clicks an element that submits or navigates, and waits until the old page is gone.</summary>
    protected void ClickAndWaitForReload(string css)
    {
        var element = Find(css);
        Click(css);
        Wait.Until(_ => IsStale(element));
    }

    /// <summary>Waits for the URL to contain <paramref name="fragment"/>; false if it never does.</summary>
    protected bool UrlContains(string fragment)
    {
        try
        {
            return Wait.Until(d => d.Url.Contains(fragment, StringComparison.Ordinal));
        }
        catch (WebDriverTimeoutException)
        {
            return false;
        }
    }

    protected static bool IsStale(IWebElement element)
    {
        try
        {
            _ = element.Enabled;
            return false;
        }
        catch (StaleElementReferenceException)
        {
            return true;
        }
    }

    protected void Type(string css, string text)
    {
        Log.Debug("Type into {Css}", css);
        var element = Find(css);
        element.Clear();
        element.SendKeys(text);
    }

    protected void SelectByText(string css, string text)
    {
        Log.Debug("Select '{Text}' in {Css}", text, css);
        // Options of dependent dropdowns (e.g. region) are loaded by AJAX, so wait until the option exists.
        Wait.Until(_ => new SelectElement(Find(css)).Options.Any(o => o.Text.Trim() == text));
        new SelectElement(Find(css)).SelectByText(text);
    }
}
