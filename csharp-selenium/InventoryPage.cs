using System.Globalization;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

public class InventoryPage : BasePage
{
    private static readonly By CartBadge = By.CssSelector("[data-test='shopping-cart-badge']");
    private static readonly By CartLink = By.CssSelector("[data-test='shopping-cart-link']");
    private static readonly By SortMenu = By.CssSelector("[data-test='product-sort-container']");
    private static readonly By AddButtons = By.CssSelector("button[data-test^='add-to-cart']");
    private static readonly By Prices = By.CssSelector("[data-test='inventory-item-price']");

    public InventoryPage(IWebDriver driver) : base(driver) { }

    public InventoryPage AddItems(int count)
    {
        for (var i = 0; i < count; i++) Click(AddButtons);
        return this;
    }

    public InventoryPage SortBy(string optionValue)
    {
        new SelectElement(WaitVisible(SortMenu)).SelectByValue(optionValue);
        return this;
    }

    public List<decimal> PriceList() => Driver.FindElements(Prices)
        .Select(e => decimal.Parse(e.Text.Replace("$", ""), CultureInfo.InvariantCulture)).ToList();

    public string CartCount() => WaitVisible(CartBadge).Text;
    public void OpenCart() => Click(CartLink);
}
