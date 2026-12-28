# Ready-to-use code library

Extracted from the author-provided PDF. Original page numbers are retained. Review code blocks and page-break joins before running.


## PDF page 65

```text
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
public static class DriverFactory
{
   public static IWebDriver Create(string browser, bool headless)
   {
      switch (browser.ToLower())
      {
      case "firefox":
             var ff = new FirefoxOptions();
             if (headless) ff.AddArgument("-headless");
             return new FirefoxDriver(ff);
      case "edge":
             var ed = new EdgeOptions();
             if (headless) ed.AddArgument("--headless=new");
          return new EdgeDriver(ed);
      default:
             var ch = new ChromeOptions();
             if (headless) ch.AddArgument("--headless=new");
          ch.AddArgument("--window-size=1920,1080");
             return new ChromeDriver(ch);
      }
   }
}
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
public abstract class BasePage
{
   protected readonly IWebDriver Driver;
   private readonly WebDriverWait _wait;
   protected BasePage(IWebDriver driver, int timeoutSeconds = 10)
   {
      Driver = driver;
      _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
   }
```


## PDF page 66

```text
   protected IWebElement WaitVisible(By locator) =>
      _wait.Until(d =>
      {
      var el = d.FindElement(locator);
      return el.Displayed ? el : null;
      });
   protected void Click(By locator) => WaitVisible(locator).Click();
   protected void Type(By locator, string text)
   {
      var el = WaitVisible(locator);
      el.Clear();
      el.SendKeys(text);
   }
}
using OpenQA.Selenium;
public class LoginPage : BasePage
{
   private static readonly By User = By.Id("user-name");
   private static readonly By Pass = By.Id("password");
   private static readonly By LoginBtn = By.Id("login-button");
   private static readonly By Error = By.CssSelector("[data-test='error']");
   public LoginPage(IWebDriver driver) : base(driver) { }
   public LoginPage Open()
   {
      Driver.Navigate().GoToUrl("https://www.saucedemo.com");
      return this;
   }
   public void LoginAs(string user, string pass)
   {
      Type(User, user);
      Type(Pass, pass);
      Click(LoginBtn);
   }
   public string ErrorText() => WaitVisible(Error).Text;
}
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
public abstract class TestBase
{
   protected IWebDriver Driver;
   [SetUp]
   public void Start() => Driver = DriverFactory.Create("chrome", headless: false);
   [TearDown]
   public void Stop()
   {
      if (TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed)
      {
      var file = TestContext.CurrentContext.Test.Name + ".png";
      ((ITakesScreenshot)Driver).GetScreenshot().SaveAsFile(file);
      TestContext.AddTestAttachment(file);
      }
      Driver.Quit();
   }
}
```


## PDF page 67

```text
[TestFixture]
public class LoginTests : TestBase
{
   [Test]
   public void LockedUser_SeesError()
   {
      var page = new LoginPage(Driver).Open();
      page.LoginAs("locked_out_user", "secret_sauce");
      Assert.That(page.ErrorText(), Does.Contain("locked out"));
   }
}
import pytest
from pages.login_page import LoginPage
@pytest.fixture(scope="session")
def browser_context_args(browser_context_args):
   return {
      **browser_context_args,
      "viewport": {"width": 1366, "height": 768},
      "locale": "en-IN",
   }
@pytest.fixture
def login_page(page):
   return LoginPage(page).open()
from playwright.sync_api import Page
class LoginPage:
   URL = "https://www.saucedemo.com"
   def __init__(self, page: Page):
      self.page = page
      self.username = page.get_by_placeholder("Username")
      self.password = page.get_by_placeholder("Password")
      self.login_btn = page.get_by_role("button", name="Login")
      self.error = page.locator("[data-test='error']")
   def open(self):
      self.page.goto(self.URL)
      return self
   def login_as(self, user, pwd):
      self.username.fill(user)
      self.password.fill(pwd)
      self.login_btn.click()
import pytest
from playwright.sync_api import expect
```


## PDF page 68

```text
@pytest.mark.parametrize("user, pwd, message", [
   ("locked_out_user", "secret_sauce", "locked out"),
   ("standard_user", "wrong_password", "do not match"),
])
def test_login_errors(login_page, user, pwd, message):
   login_page.login_as(user, pwd)
   expect(login_page.error).to_contain_text(message)
# save_state.py (run once)
from playwright.sync_api import sync_playwright
with sync_playwright() as p:
   browser = p.chromium.launch()
   context = browser.new_context()
   page = context.new_page()
   page.goto("https://www.saucedemo.com")
   page.get_by_placeholder("Username").fill("standard_user")
   page.get_by_placeholder("Password").fill("secret_sauce")
   page.get_by_role("button", name="Login").click()
   context.storage_state(path="auth/state.json")
   browser.close()
# In a test or fixture, reuse it:
# context = browser.new_context(storage_state="auth/state.json")
def test_api_get_post(playwright):
   api = playwright.request.new_context(
      base_url="https://jsonplaceholder.typicode.com")
   res = api.get("/posts/1")
   assert res.ok
   assert res.json()["id"] == 1
   api.dispose()
from playwright.sync_api import expect
def test_empty_list_message(page):
   page.route("**/api/items",
            lambda route: route.fulfill(json={"items": []}))
   page.goto("https://your-app.example/items")
   expect(page.get_by_text("No items found")).to_be_visible()
name: tests
on: [push, pull_request]
jobs:
 test:
   runs-on: ubuntu-latest
   steps:
    - uses: actions/checkout@v4
    - uses: actions/setup-python@v5
      with:
        python-version: "3.12"
    - run: pip install -r requirements.txt
    - run: playwright install --with-deps chromium
    - run: pytest --tracing retain-on-failure
    - uses: actions/upload-artifact@v4
      if: always()
      with:
        name: test-results
        path: test-results/
```
