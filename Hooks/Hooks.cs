using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using Microsoft.Extensions.Configuration;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
using Reqnroll;
using Reqnroll.BoDi;
using SpecflowDemo.Utilities;
using System;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading;
using WebDriverManager;
using WebDriverManager.DriverConfigs.Impl;




[Binding]
public class Hooks
{
    
    private static ExtentReports? extentReport;
    private static ExtentTest? test;
    private readonly DriverContext _driverContext;
    private readonly IConfiguration _configuration;
    private ScenarioContext? _scenarioContext;
    //private IWebDriver driver;
    public Hooks(DriverContext driverContext, IConfiguration configuration, ScenarioContext scenarioContext)
    {
        _driverContext = driverContext;
        _configuration = configuration;
        _scenarioContext = scenarioContext;
    }

    [BeforeTestRun(Order = 0)]
    public static void RegisterConfiguration(IObjectContainer container)
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        container.RegisterInstanceAs<IConfiguration>(config);

        container.RegisterTypeAs<DriverContext, DriverContext>();
    }

    [BeforeTestRun(Order = 1)]
    public static void SetupReport()
    {
        string reportPath = Path.Combine(
            Directory.GetParent(Directory.GetCurrentDirectory()).Parent.Parent.FullName,
            "index.html"
        );

        extentReport = new ExtentReports();
        var htmlReporter = new ExtentSparkReporter(reportPath);
        extentReport.AttachReporter(htmlReporter);
        extentReport.AddSystemInfo("Environment", "QA");
        extentReport.AddSystemInfo("Tester", "Preeti");
    }



    [BeforeScenario]
    public void StartBrowser()
    {
       // test = extentReport?.CreateTest(_scenarioContext.ScenarioInfo.Title);

        string browserName = _configuration["browser"]; //ConfigurationManager.AppSettings["browser"];
        InitBrowser(browserName);

        _driverContext.Driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
        _driverContext.Driver.Manage().Window.Maximize();

        
        // Store driver in context for step definitions if needed
        _scenarioContext["driver"] = _driverContext.Driver;
    }

    private void InitBrowser(string browserName)
    {
        switch (browserName.ToLower())
        {
            case "chrome":
                //new WebDriverManager.DriverManager().SetUpDriver(new ChromeConfig(), version:"Latest");
                UpdateChromeDriverVersion();
                var options = new ChromeOptions();
                options.AddArgument("--start-maximized");
                options.AddArgument("--incognito");
                _driverContext.Driver = new ChromeDriver(options);
                break;

            case "edge":
                new WebDriverManager.DriverManager().SetUpDriver(new EdgeConfig());
                _driverContext.Driver = new EdgeDriver();
                break;

            case "firefox":
                new WebDriverManager.DriverManager().SetUpDriver(new FirefoxConfig());
                _driverContext.Driver = new FirefoxDriver();
                break;

            default:
                throw new ArgumentException($"Unsupported browser: {browserName}");
        }
    }

    [AfterScenario]
    public void CloseBrowser()
    {
        if (_driverContext.Driver != null)
        {
            var status = _scenarioContext?.ScenarioExecutionStatus;
            test?.Log(Status.Pass, "Executed end-to-end flow");

            if (status.ToString() == "TestError")
            {
                var screenshot = ((ITakesScreenshot)_driverContext.Driver).GetScreenshot().AsBase64EncodedString;
                var media = MediaEntityBuilder.CreateScreenCaptureFromBase64String(screenshot, "Failure Screenshot").Build();
                test?.Fail("Scenario Failed", media);
            }

            _driverContext.Driver.Quit();
           
        }
    }

    [AfterTestRun]
    public static void Cleanup()
    {
        extentReport?.Flush();
    }
   

    private void UpdateChromeDriverVersion()
    {
        var userProfile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        var cachePath = Path.Combine(userProfile, ".wdm", "chromedriver");

        // Delete old cached ChromeDriver folder
        if (Directory.Exists(cachePath))
        {
            Directory.Delete(cachePath, true);
            Console.WriteLine("Old ChromeDriver cache deleted.");
        }
        var chromePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Google", "Chrome", "Application", "chrome.exe");

        var versionInfo = FileVersionInfo.GetVersionInfo(chromePath);
        if (versionInfo == null || string.IsNullOrEmpty(versionInfo.ProductVersion))
            throw new Exception($"Unable to retrieve Chrome version from {chromePath}");

        string majorVersion = Regex.Match(versionInfo.ProductVersion, @"^\d+").Value;
        if (string.IsNullOrEmpty(majorVersion))
            throw new Exception($"Failed to extract major version from {versionInfo.ProductVersion}");

        new DriverManager().SetUpDriver(new ChromeConfig(), version: majorVersion);

    }
}
