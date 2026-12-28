using OpenQA.Selenium;

public class LoginPage : BasePage
{
    private static readonly By User = By.Id("user-name");
    private static readonly By Pass = By.Id("password");
    private static readonly By LoginButton = By.Id("login-button");
    private static readonly By Error = By.CssSelector("[data-test='error']");

    public LoginPage(IWebDriver driver) : base(driver) { }

    public LoginPage Open()
    {
        Driver.Navigate().GoToUrl(Settings.BaseUrl);
        return this;
    }

    public void LoginAs(string user, string password)
    {
        Type(User, user);
        Type(Pass, password);
        Click(LoginButton);
    }

    public string ErrorText() => WaitVisible(Error).Text;
}
