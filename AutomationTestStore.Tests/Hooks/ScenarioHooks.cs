using AutomationTestStore.Tests.Core;
using OpenQA.Selenium;
using Reqnroll;
using Reqnroll.BoDi;
using Serilog;

namespace AutomationTestStore.Tests.Hooks;

[Binding]
public sealed class ScenarioHooks
{
    private const string BrowserColumn = "browser";

    private readonly IObjectContainer container;
    private readonly ScenarioContext scenarioContext;

    public ScenarioHooks(IObjectContainer container, ScenarioContext scenarioContext)
    {
        this.container = container;
        this.scenarioContext = scenarioContext;
    }

    [BeforeTestRun]
    public static void BeforeTestRun()
    {
        LoggerConfig.Init();
        Log.Information("Test run started. Base URL: {BaseUrl}, headless: {Headless}",
            TestSettings.Instance.BaseUrl, TestSettings.Instance.Headless);
    }

    [AfterTestRun]
    public static void AfterTestRun()
    {
        Log.Information("Test run finished");
        Log.CloseAndFlush();
    }

    [BeforeScenario]
    public void StartBrowser()
    {
        var browserName = scenarioContext.ScenarioInfo.Arguments[BrowserColumn] as string ?? "unknown";
        var log = Log.ForContext("Browser", browserName).ForContext("Scenario", scenarioContext.ScenarioInfo.Title);
        container.RegisterInstanceAs(log);

        log.Information("Scenario started");
        DriverManager.Instance.Start(ParseBrowser(browserName));
    }

    [AfterStep]
    public void LogStep()
    {
        var step = scenarioContext.StepContext.StepInfo;
        var log = container.Resolve<ILogger>();
        if (scenarioContext.TestError is null)
        {
            log.Information("Step passed: {Keyword} {Text}", step.StepDefinitionType, step.Text);
        }
        else
        {
            log.Error(scenarioContext.TestError, "Step failed: {Keyword} {Text}", step.StepDefinitionType, step.Text);
        }
    }

    [AfterScenario]
    public void QuitBrowser()
    {
        var log = container.Resolve<ILogger>();
        log.Information("Scenario finished with status {Status}", scenarioContext.ScenarioExecutionStatus);
        try
        {
            if (scenarioContext.TestError is not null)
            {
                SaveScreenshot(log);
            }
        }
        finally
        {
            DriverManager.Instance.Quit();
        }
    }

    private void SaveScreenshot(ILogger log)
    {
        try
        {
            var file = Path.Combine(AppContext.BaseDirectory, "logs", $"failed-{DateTime.Now:yyyyMMdd-HHmmss-fff}.png");
            ((ITakesScreenshot)DriverManager.Instance.Driver).GetScreenshot().SaveAsFile(file);
            log.Error("Screenshot of the failure: {File}", file);
        }
        catch (Exception e)
        {
            // A crashed browser cannot take a screenshot; the step error is already logged.
            log.Warning(e, "Could not take a screenshot");
        }
    }

    private static BrowserType ParseBrowser(string browserName) =>
        Enum.TryParse<BrowserType>(browserName, ignoreCase: true, out var browser)
            ? browser
            : throw new InvalidOperationException(
                $"Unsupported browser '{browserName}'. Every scenario needs a '{BrowserColumn}' Examples column " +
                $"with one of: {string.Join(", ", Enum.GetNames<BrowserType>())}.");
}
