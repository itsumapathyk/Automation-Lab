using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;

public static class DriverFactory
{
    public static IWebDriver Create(string browser, bool headless)
    {
        switch (browser.ToLowerInvariant())
        {
            case "firefox":
                var firefox = new FirefoxOptions();
                if (headless) firefox.AddArgument("-headless");
                return new FirefoxDriver(firefox);
            case "edge":
                var edge = new EdgeOptions();
                if (headless) edge.AddArgument("--headless=new");
                return new EdgeDriver(edge);
            default:
                var chrome = new ChromeOptions();
                if (headless) chrome.AddArgument("--headless=new");
                chrome.AddArgument("--window-size=1920,1080");
                return new ChromeDriver(chrome);
        }
    }
}
