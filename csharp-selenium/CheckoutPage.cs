using OpenQA.Selenium;

public class CheckoutPage : BasePage
{
    private static By Field(string name) => By.CssSelector($"[data-test='{name}']");
    public CheckoutPage(IWebDriver driver) : base(driver) { }
    public CheckoutPage Start() { Click(Field("checkout")); return this; }

    public CheckoutPage FillDetails(string first, string last, string postal)
    {
        Type(Field("firstName"), first);
        Type(Field("lastName"), last);
        Type(Field("postalCode"), postal);
        Click(Field("continue"));
        return this;
    }

    public void Finish() => Click(Field("finish"));
    public string CompleteHeader() => WaitVisible(Field("complete-header")).Text;
}
