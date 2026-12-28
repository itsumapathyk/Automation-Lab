using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;

public abstract class TestBase
{
    protected IWebDriver Driver = null!;

    [SetUp]
    public void Start() => Driver = DriverFactory.Create(Settings.Browser, Settings.Headless);

    [TearDown]
    public void Stop()
    {
        if (Driver is null) return;
        try
        {
            if (TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed)
            {
                var file = Path.Combine(TestContext.CurrentContext.WorkDirectory,
                    TestContext.CurrentContext.Test.Name + ".png");
                ((ITakesScreenshot)Driver).GetScreenshot().SaveAsFile(file);
                TestContext.AddTestAttachment(file);
            }
        }
        finally { Driver.Quit(); }
    }
}
