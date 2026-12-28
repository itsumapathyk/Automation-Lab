using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

public abstract class BasePage
{
    protected readonly IWebDriver Driver;
    private readonly WebDriverWait wait;

    protected BasePage(IWebDriver driver, int timeoutSeconds = 10)
    {
        Driver = driver;
        wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
    }

    protected IWebElement WaitVisible(By locator) => wait.Until(d =>
    {
        var element = d.FindElement(locator);
        return element.Displayed ? element : null;
    })!;

    protected void Click(By locator) => WaitVisible(locator).Click();

    protected void Type(By locator, string text)
    {
        var element = WaitVisible(locator);
        element.Clear();
        element.SendKeys(text);
    }
}
