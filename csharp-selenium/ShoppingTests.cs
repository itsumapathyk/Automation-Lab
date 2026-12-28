using NUnit.Framework;

[TestFixture]
public class ShoppingTests : TestBase
{
    private InventoryPage LoginToInventory()
    {
        new LoginPage(Driver).Open().LoginAs(Settings.User, Settings.Password);
        return new InventoryPage(Driver);
    }

    [Test, Category("Smoke")]
    public void Login_OpensProducts()
    {
        var inventory = LoginToInventory();
        Assert.That(inventory.AddItems(1).CartCount(), Is.EqualTo("1"));
    }

    [Test, Category("Regression")]
    public void Sorting_LowToHigh()
    {
        var prices = LoginToInventory().SortBy("lohi").PriceList();
        Assert.That(prices, Is.Ordered);
    }

    [Test, Category("Regression")]
    public void Checkout_Completes()
    {
        var inventory = LoginToInventory();
        inventory.AddItems(1).OpenCart();
        var checkout = new CheckoutPage(Driver).Start().FillDetails("Asha", "Kumar", "600001");
        checkout.Finish();
        Assert.That(checkout.CompleteHeader(), Is.EqualTo("Thank you for your order!"));
    }
}
