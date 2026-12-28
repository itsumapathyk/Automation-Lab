# Practice lab code examples

Extracted from the author-provided PDF. Original page numbers are retained. Review code blocks and page-break joins before running.


## PDF page 43

```text
tests/test_lab01_login.py
import re
import pytest
from playwright.sync_api import Page, expect
URL = "https://www.saucedemo.com"
def login(page: Page, user: str, pwd: str):
   page.goto(URL)
   page.get_by_placeholder("Username").fill(user)
   page.get_by_placeholder("Password").fill(pwd)
   page.get_by_role("button", name="Login").click()
def test_valid_login_opens_products_page(page: Page):
   login(page, "standard_user", "secret_sauce")
   expect(page).to_have_url(re.compile("inventory"))
   expect(page.locator("[data-test='title']")).to_have_text("Products")
def test_locked_out_user_sees_error(page: Page):
   login(page, "locked_out_user", "secret_sauce")
   expect(page.locator("[data-test='error']")).to_contain_text("locked out")
@pytest.mark.parametrize("user, pwd, message", [
   ("standard_user", "wrong_password", "do not match"),
   ("", "secret_sauce", "Username is required"),
   ("standard_user", "", "Password is required"),
])
def test_invalid_login_shows_message(page: Page, user, pwd, message):
   login(page, user, pwd)
   expect(page.locator("[data-test='error']")).to_contain_text(message)
Lab01LoginTests.cs (uses DriverFactory, BasePage, LoginPage and TestBase from the Code Library)
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
[TestFixture]
public class Lab01LoginTests : TestBase
{
   [Test]
   public void ValidLogin_OpensProductsPage()
   {
      new LoginPage(Driver).Open().LoginAs("standard_user", "secret_sauce");
```


## PDF page 44

```text
      new WebDriverWait(Driver, TimeSpan.FromSeconds(10))
```


## PDF page 45

```text
          .Until(d => d.Url.Contains("inventory"));
      var title = Driver.FindElement(By.CssSelector("[data-test='title']"));
      Assert.That(title.Text, Is.EqualTo("Products"));
   }
   [Test]
   public void LockedOutUser_SeesError()
   {
      var page = new LoginPage(Driver).Open();
      page.LoginAs("locked_out_user", "secret_sauce");
      Assert.That(page.ErrorText(), Does.Contain("locked out"));
   }
   [TestCase("standard_user", "wrong_password", "do not match")]
   [TestCase("", "secret_sauce", "Username is required")]
   [TestCase("standard_user", "", "Password is required")]
   public void InvalidLogin_ShowsMessage(string user, string pwd, string message)
   {
      var page = new LoginPage(Driver).Open();
      page.LoginAs(user, pwd);
      Assert.That(page.ErrorText(), Does.Contain(message));
   }
}
tests/test_lab02_cart.py
from playwright.sync_api import Page, expect
URL = "https://www.saucedemo.com"
ADD_BUTTONS = "button[data-test^='add-to-cart']"
def login_and_add(page: Page, count: int):
   page.goto(URL)
   page.get_by_placeholder("Username").fill("standard_user")
   page.get_by_placeholder("Password").fill("secret_sauce")
   page.get_by_role("button", name="Login").click()
   for _ in range(count):
      page.locator(ADD_BUTTONS).first.click()  # the clicked button turns into Remove
def test_cart_badge_counts_added_items(page: Page):
   login_and_add(page, 2)
   expect(page.locator("[data-test='shopping-cart-badge']")).to_have_text("2")
def test_removing_an_item_updates_the_cart(page: Page):
   login_and_add(page, 2)
   page.locator("[data-test='shopping-cart-link']").click()
   cart_items = page.locator("[data-test='cart-list'] [data-test='inventory-item']")
   expect(cart_items).to_have_count(2)
   page.locator("button[data-test^='remove']").first.click()
   expect(cart_items).to_have_count(1)
   expect(page.locator("[data-test='shopping-cart-badge']")).to_have_text("1")
def test_sort_price_low_to_high(page: Page):
   login_and_add(page, 0)
   page.locator("[data-test='product-sort-container']").select_option("lohi")
   texts = page.locator("[data-test='inventory-item-price']").all_inner_texts()
   prices = [float(t.replace("$", "")) for t in texts]
   assert prices == sorted(prices), f"Prices are not in ascending order: {prices}"
Lab02CartTests.cs
using System.Globalization;
```


## PDF page 46

```text
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
[TestFixture]
public class Lab02CartTests : TestBase
{
   private WebDriverWait Wait => new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
   private void LoginAndAdd(int count)
   {
      new LoginPage(Driver).Open().LoginAs("standard_user", "secret_sauce");
   for (int i = 0; i < count; i++)
      {
      // Find the button again each time: the clicked one turns into Remove
   Wait.Until(d => d.FindElement(By.CssSelector("button[data-test^='add-to-
cart']"))).Click();
      }
   }
   [Test]
   public void CartBadge_CountsAddedItems()
   {
      LoginAndAdd(2);
      var badge = Wait.Until(d => d.FindElement(By.CssSelector("[data-test='shopping-cart-
badge']")));
      Assert.That(badge.Text, Is.EqualTo("2"));
   }
   [Test]
   public void SortLowToHigh_PricesAreAscending()
   {
      LoginAndAdd(0);
      var sort = Wait.Until(d =>
      d.FindElement(By.CssSelector("[data-test='product-sort-container']")));
   new SelectElement(sort).SelectByValue("lohi");
      var prices = Driver.FindElements(By.CssSelector("[data-test='inventory-item-price']"))
          .Select(e => decimal.Parse(e.Text.Replace("$", ""), CultureInfo.InvariantCulture))
          .ToList();
      Assert.That(prices, Is.Ordered);
   }
}
tests/data/checkout.json
[
 {"first": "Asha", "last": "Kumar", "postal": "600001"},
 {"first": "Ravi", "last": "Shankar", "postal": "625001"},
 {"first": "Li", "last": "Wei", "postal": "10001"}
]
tests/test_lab03_checkout.py
import json
from pathlib import Path
import pytest
from playwright.sync_api import Page, expect
URL = "https://www.saucedemo.com"
PEOPLE = json.loads((Path(__file__).parent / "data" / "checkout.json").read_text())
def open_checkout(page: Page):
   page.goto(URL)
   page.get_by_placeholder("Username").fill("standard_user")
   page.get_by_placeholder("Password").fill("secret_sauce")
```


## PDF page 47

```text
   page.get_by_role("button", name="Login").click()
   page.locator("button[data-test^='add-to-cart']").first.click()
   page.locator("[data-test='shopping-cart-link']").click()
   page.locator("[data-test='checkout']").click()
def fill_details(page: Page, first: str, last: str, postal: str):
   page.locator("[data-test='firstName']").fill(first)
   page.locator("[data-test='lastName']").fill(last)
   page.locator("[data-test='postalCode']").fill(postal)
   page.locator("[data-test='continue']").click()
@pytest.mark.parametrize("person", PEOPLE, ids=lambda p: p["first"])
def test_checkout_completes(page: Page, person):
   open_checkout(page)
   fill_details(page, person["first"], person["last"], person["postal"])
   page.locator("[data-test='finish']").click()
   expect(page.locator("[data-test='complete-header']")).to_have_text("Thank you for your order!")
def test_checkout_requires_postal_code(page: Page):
   open_checkout(page)
   fill_details(page, "Asha", "Kumar", "")
   expect(page.locator("[data-test='error']")).to_contain_text("Postal Code is required")
Lab03CheckoutTests.cs (and checkout.json set to Copy to Output Directory)
using System.Text.Json;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
public record Person(string First, string Last, string Postal);
[TestFixture]
public class Lab03CheckoutTests : TestBase
{
   private WebDriverWait Wait => new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
   // checkout.json holds the same three people as the Python version
   public static IEnumerable<TestCaseData> People()
   {
      var json = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "checkout.json"));
      var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
   foreach (var p in JsonSerializer.Deserialize<List<Person>>(json, options)!)
      yield return new TestCaseData(p).SetName($"Checkout_{p.First}");
   }
   private IWebElement Find(string dataTest) =>
      Wait.Until(d => d.FindElement(By.CssSelector($"[data-test='{dataTest}']")));
   private void OpenCheckout()
   {
      new LoginPage(Driver).Open().LoginAs("standard_user", "secret_sauce");
      Wait.Until(d => d.FindElement(By.CssSelector("button[data-test^='add-to-cart']"))).Click();
      Find("shopping-cart-link").Click();
      Find("checkout").Click();
   }
   private void FillDetails(string first, string last, string postal)
   {
      Find("firstName").SendKeys(first);
      Find("lastName").SendKeys(last);
      Find("postalCode").SendKeys(postal);
      Find("continue").Click();
   }
   [TestCaseSource(nameof(People))]
   public void Checkout_Completes(Person
   person)
```


## PDF page 48

```text
   {
      OpenCheckout();
      FillDetails(person.First, person.Last, person.Postal);
      Find("finish").Click();
      Assert.That(Find("complete-header").Text, Is.EqualTo("Thank you for your order!"));
   }
   [Test]
   public void Checkout_RequiresPostalCode()
   {
      OpenCheckout();
      FillDetails("Asha", "Kumar", "");
      Assert.That(Find("error").Text, Does.Contain("Postal Code is required"));
   }
}
tests/test_lab04_controls.py
from playwright.sync_api import Page, expect
BASE = "https://the-internet.herokuapp.com"
def test_dropdown(page: Page):
   page.goto(f"{BASE}/dropdown")
   page.locator("#dropdown").select_option("2")
   expect(page.locator("#dropdown")).to_have_value("2")
def test_checkboxes(page: Page):
   page.goto(f"{BASE}/checkboxes")
   boxes = page.locator("#checkboxes input")
   boxes.nth(0).check()
   expect(boxes.nth(0)).to_be_checked()
   boxes.nth(1).uncheck()
   expect(boxes.nth(1)).not_to_be_checked()
def test_js_alert_accept(page: Page):
   page.goto(f"{BASE}/javascript_alerts")
   page.once("dialog", lambda dialog: dialog.accept())
   page.get_by_role("button", name="Click for JS Alert").click()
   expect(page.locator("#result")).to_have_text("You successfully clicked an alert")
def test_js_confirm_dismiss(page: Page):
   page.goto(f"{BASE}/javascript_alerts")
   page.once("dialog", lambda dialog: dialog.dismiss())
   page.get_by_role("button", name="Click for JS Confirm").click()
   expect(page.locator("#result")).to_have_text("You clicked: Cancel")
def test_js_prompt_text(page: Page):
   page.goto(f"{BASE}/javascript_alerts")
   page.once("dialog", lambda dialog: dialog.accept("Hello"))
   page.get_by_role("button", name="Click for JS Prompt").click()
   expect(page.locator("#result")).to_have_text("You entered: Hello")
def test_hover_shows_user_name(page: Page):
   page.goto(f"{BASE}/hovers")
   figure = page.locator(".figure").first
   figure.hover()
   expect(figure.locator("h5")).to_have_text("name: user1")
```


## PDF page 49

```text
def test_link_opens_new_window(page: Page):
   page.goto(f"{BASE}/windows")
   with page.expect_popup() as popup_info:
      page.get_by_role("link", name="Click Here").click()
   popup = popup_info.value
   expect(popup.locator("h3")).to_have_text("New Window")
def test_file_upload(page: Page, tmp_path):
   # The practice page rejects .exe and .js files and files over 2 MB, so use a small text file
   file = tmp_path / "hello.txt"
   file.write_text("hello")
   page.goto(f"{BASE}/upload")
   page.set_input_files("#file-upload", str(file))
   page.click("#file-submit")
   expect(page.locator("#uploaded-files")).to_have_text("hello.txt")
def test_iframe_editor(page: Page):
   page.goto(f"{BASE}/iframe")
   editor = page.frame_locator("#mce_0_ifr").locator("body")
   editor.fill("Typed by Playwright")
   expect(editor).to_have_text("Typed by Playwright")
Lab04ControlsTests.cs
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
[TestFixture]
public class Lab04ControlsTests : TestBase
{
   private const string Base = "https://the-internet.herokuapp.com";
   private WebDriverWait Wait => new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
   [Test]
   public void Dropdown_SelectsOption()
   {
      Driver.Navigate().GoToUrl($"{Base}/dropdown");
      var select = new SelectElement(Driver.FindElement(By.Id("dropdown")));
      select.SelectByValue("2");
      Assert.That(select.SelectedOption.Text, Is.EqualTo("Option 2")); }
   [Test]
   public void Checkboxes_CanBeToggled()
   {
      Driver.Navigate().GoToUrl($"{Base}/checkboxes");
      var boxes = Driver.FindElements(By.CssSelector("#checkboxes input"));
      if (!boxes[0].Selected) boxes[0].Click();
      if (boxes[1].Selected) boxes[1].Click();
      Assert.That(boxes[0].Selected, Is.True);
      Assert.That(boxes[1].Selected, Is.False);
   }
   [Test]
   public void JsAlert_CanBeAccepted()
   {
      Driver.Navigate().GoToUrl($"{Base}/javascript_alerts");
      Driver.FindElement(By.XPath("//button[normalize-space()='Click for JS Alert']")).Click();
      var alert = Wait.Until(d =>
      {
      try { return d.SwitchTo().Alert(); }
      catch (NoAlertPresentException) { return null; }
      });
      alert.Accept();
      var result = Driver.FindElement(By.Id("result")).Text;
      Assert.That(result, Is.EqualTo("You successfully clicked an alert"));
   }
```


## PDF page 50

```text
   [Test]
   public void Hover_ShowsUserName()
   {
      Driver.Navigate().GoToUrl($"{Base}/hovers");
      var figure = Driver.FindElements(By.ClassName("figure"))[0];
      new Actions(Driver).MoveToElement(figure).Perform();
      var caption = figure.FindElement(By.TagName("h5"));
      Wait.Until(_ => caption.Displayed);
      Assert.That(caption.Text, Is.EqualTo("name: user1"));
   }
   [Test]
   public void Link_OpensNewWindow()
   {
      Driver.Navigate().GoToUrl($"{Base}/windows");
      var original = Driver.CurrentWindowHandle;
      Driver.FindElement(By.LinkText("Click Here")).Click();
      Wait.Until(d => d.WindowHandles.Count == 2);
      Driver.SwitchTo().Window(Driver.WindowHandles.First(h => h != original));
   Assert.That(Driver.FindElement(By.TagName("h3")).Text, Is.EqualTo("New Window"));
      Driver.SwitchTo().Window(original);
   }
   [Test]
   public void FileUpload_ShowsFileName()
   {
      var path = Path.Combine(Path.GetTempPath(), "hello.txt");
      File.WriteAllText(path, "hello");
      Driver.Navigate().GoToUrl($"{Base}/upload");
      Driver.FindElement(By.Id("file-upload")).SendKeys(path);
      Driver.FindElement(By.Id("file-submit")).Click();
      var uploaded = Wait.Until(d => d.FindElement(By.Id("uploaded-files")));
      Assert.That(uploaded.Text.Trim(), Is.EqualTo("hello.txt"));
   }
   [Test]
   public void IFrame_EditorAcceptsText()
   {
      Driver.Navigate().GoToUrl($"{Base}/iframe");
      Wait.Until(d =>
      {
      try { d.SwitchTo().Frame("mce_0_ifr"); return true; }
      catch (NoSuchFrameException) { return false; }
      });
      var body = Driver.FindElement(By.TagName("body"));
      body.Clear();
      body.SendKeys("Typed by Selenium");
      Assert.That(body.Text, Is.EqualTo("Typed by Selenium"));
      Driver.SwitchTo().DefaultContent();
   }
}
tests/test_lab05_waits.py
import pytest
from playwright.sync_api import Page, expect
BASE = "https://the-internet.herokuapp.com"
@pytest.mark.parametrize("example", [1, 2])
def test_dynamic_loading(page: Page, example):
   page.goto(f"{BASE}/dynamic_loading/{example}")
   page.get_by_role("button", name="Start").click()
   # The page needs about 5 seconds, which is the default timeout.
   # Give the assertion more time instead of adding a sleep.
   expect(page.locator("#finish")).to_have_text("Hello World!", timeout=10_000)
```


## PDF page 51

```text
def test_remove_and_add_checkbox(page: Page):
   page.goto(f"{BASE}/dynamic_controls")
   page.get_by_role("button", name="Remove").click()
   expect(page.locator("#message")).to_have_text("It's gone!", timeout=10_000)
   expect(page.locator("#checkbox")).to_have_count(0)
   page.get_by_role("button", name="Add").click()
   expect(page.locator("#message")).to_have_text("It's back!", timeout=10_000)
   expect(page.locator("#checkbox")).to_have_count(1)
def test_enable_input_field(page: Page):
   page.goto(f"{BASE}/dynamic_controls")
   field = page.locator("#input-example input")
   expect(field).to_be_disabled()
   page.get_by_role("button", name="Enable").click()
   expect(field).to_be_enabled(timeout=10_000)
   expect(page.locator("#message")).to_have_text("It's enabled!")
Lab05WaitsTests.cs
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
[TestFixture]
public class Lab05WaitsTests : TestBase
{
   private const string Base = "https://the-internet.herokuapp.com";
   private WebDriverWait Wait => new WebDriverWait(Driver, TimeSpan.FromSeconds(15));
   [TestCase(1)]
   [TestCase(2)]
   public void DynamicLoading_ShowsHelloWorld(int example)
   {
      Driver.Navigate().GoToUrl($"{Base}/dynamic_loading/{example}");
      Driver.FindElement(By.CssSelector("#start button")).Click();
      var finish = Wait.Until(d =>
      {
      var el = d.FindElements(By.Id("finish")).FirstOrDefault();
   return el != null && el.Displayed ? el : null;
      });
      Assert.That(finish.Text, Is.EqualTo("Hello World!"));
   }
   [Test]
   public void DynamicControls_RemoveCheckbox()
   {
      Driver.Navigate().GoToUrl($"{Base}/dynamic_controls");
      Driver.FindElement(By.XPath("//button[normalize-space()='Remove']")).Click();
      Wait.Until(d => d.FindElements(By.Id("message")).FirstOrDefault()?.Text == "It's gone!");
      Assert.That(Driver.FindElements(By.Id("checkbox")), Is.Empty);
   }
   [Test]
   public void DynamicControls_EnableInput()
   {
      Driver.Navigate().GoToUrl($"{Base}/dynamic_controls");
      var field = Driver.FindElement(By.CssSelector("#input-example input"));
      Assert.That(field.Enabled, Is.False);
      Driver.FindElement(By.XPath("//button[normalize-space()='Enable']")).Click();
      Wait.Until(_ => field.Enabled);
      Wait.Until(d => d.FindElements(By.Id("message")).FirstOrDefault()?.Text == "It's enabled!");
   }
}
```


## PDF page 52

```text
tests/test_lab06_tables.py
from playwright.sync_api import Page, expect
URL = "https://the-internet.herokuapp.com/tables"
def column_values(page: Page, table: str, column: int) -> list[str]:
   """Read one column of a table as text (column numbers start at 1)."""
   return page.locator(f"#{table} tbody tr td:nth-child({column})").all_inner_texts()
def test_sort_by_last_name_both_directions(page: Page):
   page.goto(URL)
   last_names = page.locator("#table1 tbody tr td:nth-child(1)")
   header = page.locator("#table1 thead th").first  # Last Name
   original = last_names.all_inner_texts()
   header.click()
   expect(last_names).to_have_text(sorted(original))  # waits and retries until sorted
   header.click()
   expect(last_names).to_have_text(sorted(original, reverse=True))
def test_find_a_row_by_text_and_read_a_value(page: Page):
   page.goto(URL)
   row = page.locator("#table1 tbody tr", has_text="Smith")
   assert row.locator("td").nth(3).inner_text() == "$50.00"
   assert row.locator("td").nth(2).inner_text() == "jsmith@gmail.com"
def test_dues_can_be_added_up(page: Page):
   page.goto(URL)
   dues = [float(v.replace("$", "")) for v in column_values(page, "table1", 4)]
   assert sum(dues) > 0
   assert len(dues) == 4
Lab06TablesTests.cs
using System.Globalization;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
[TestFixture]
public class Lab06TablesTests : TestBase
{
   private const string Url = "https://the-internet.herokuapp.com/tables";
   private WebDriverWait Wait => new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
   // Reads one column of a table as text (column numbers start at 1)
   private List<string> ColumnValues(string table, int column) =>
      Driver.FindElements(By.CssSelector($"#{table} tbody tr td:nth-child({column})"))
           .Select(e => e.Text).ToList();
   [Test]
   public void SortByLastName_BothDirections()
   {
      Driver.Navigate().GoToUrl(Url);
      var header = Driver.FindElements(By.CssSelector("#table1 thead th"))[0];
      var original = ColumnValues("table1", 1);
      header.Click();
      var ascending = original.OrderBy(v => v,
      StringComparer.Ordinal).ToList();
```


## PDF page 53

```text
      Wait.Until(_ => ColumnValues("table1", 1).SequenceEqual(ascending));
      header.Click();
      var descending = ascending.AsEnumerable().Reverse().ToList();
      Wait.Until(_ => ColumnValues("table1", 1).SequenceEqual(descending));
      Assert.That(ColumnValues("table1", 1), Is.Ordered.Descending); }
   [Test]
   public void FindRowByText_ReadsDue()
   {
      Driver.Navigate().GoToUrl(Url);
      var due =
Driver.FindElement(By.XPath("//table[@id='table1']//tr[td[text()='Smith']]/td[4]"));
      Assert.That(due.Text, Is.EqualTo("$50.00"));
   }
   [Test]
   public void Dues_CanBeAddedUp()
   {
      Driver.Navigate().GoToUrl(Url);
      var dues = ColumnValues("table1", 4)
      .Select(v => decimal.Parse(v.Replace("$", ""), CultureInfo.InvariantCulture)).ToList();
   Assert.That(dues.Count, Is.EqualTo(4));
      Assert.That(dues.Sum(), Is.GreaterThan(0));
   }
}
tests/test_lab07_api_crud.py
import requests
BASE = "https://jsonplaceholder.typicode.com"
# If a site ever blocks the default Python user agent, add headers={"User-Agent": "lab-tests"}.
def test_get_post_returns_expected_fields():
   response = requests.get(f"{BASE}/posts/1", timeout=10)
   assert response.status_code == 200
   body = response.json()
   assert body["id"] == 1
   assert body["userId"] == 1
   assert {"userId", "id", "title", "body"} <= set(body)
def test_create_post_returns_201_and_echoes_data():
   payload = {"title": "foo", "body": "bar", "userId": 1}
   response = requests.post(f"{BASE}/posts", json=payload, timeout=10)
   assert response.status_code == 201
   body = response.json()
   assert body["title"] == "foo"
   assert "id" in body  # this is a fake API, so the post is not really stored
def test_update_post():
   payload = {"id": 1, "title": "updated", "body": "new body", "userId": 1}
   response = requests.put(f"{BASE}/posts/1", json=payload, timeout=10)
   assert response.status_code == 200
   assert response.json()["title"] == "updated"
def test_delete_post():
   response = requests.delete(f"{BASE}/posts/1", timeout=10)
   assert response.status_code == 200
```


## PDF page 54

```text
def test_missing_post_returns_404():
   response = requests.get(f"{BASE}/posts/99999", timeout=10)
   assert response.status_code == 404
Lab07ApiCrudTests.cs
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using NUnit.Framework;
[TestFixture]
public class Lab07ApiCrudTests
{
   // Reuse one HttpClient for all requests
   private static readonly HttpClient Client = new()
   {
      BaseAddress = new Uri("https://jsonplaceholder.typicode.com"),
      Timeout = TimeSpan.FromSeconds(15)
   };
   [Test]
   public async Task GetPost_ReturnsExpectedFields()
   {
      var response = await Client.GetAsync("/posts/1");
      Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
      using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
      Assert.That(doc.RootElement.GetProperty("id").GetInt32(), Is.EqualTo(1));
   Assert.That(doc.RootElement.GetProperty("userId").GetInt32(), Is.EqualTo(1)); }
   [Test]
   public async Task CreatePost_Returns201()
   {
      var payload = new { title = "foo", body = "bar", userId = 1 };
   var response = await Client.PostAsJsonAsync("/posts", payload);
   Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));
      using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
      Assert.That(doc.RootElement.GetProperty("title").GetString(), Is.EqualTo("foo"));
   }
   [Test]
   public async Task UpdatePost_ReturnsUpdatedTitle()
   {
      var payload = new { id = 1, title = "updated", body = "new body", userId = 1 };
      var response = await Client.PutAsJsonAsync("/posts/1", payload);
      Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
      using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
   Assert.That(doc.RootElement.GetProperty("title").GetString(), Is.EqualTo("updated")); }
   [Test]
   public async Task DeletePost_Returns200()
   {
      var response = await Client.DeleteAsync("/posts/1");
      Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
   }
   [Test]
   public async Task MissingPost_Returns404()
   {
      var response = await Client.GetAsync("/posts/99999");
      Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
   }
}
```


## PDF page 55

```text
tests/test_lab08_booking_chain.py
import pytest
import requests
BASE = "https://restful-booker.herokuapp.com"
JSON = {"Accept": "application/json"}
@pytest.fixture(scope="module")
def token():
   response = requests.post(f"{BASE}/auth", timeout=15,
                        json={"username": "admin", "password": "password123"})
   assert response.status_code == 200
   return response.json()["token"]
def test_create_read_update_delete_chain(token):
   booking = {
      "firstname": "Asha", "lastname": "Kumar", "totalprice": 150, "depositpaid": True,
      "bookingdates": {"checkin": "2026-12-01", "checkout": "2026-12-05"},
      "additionalneeds": "Breakfast",
   }
   # Create, and keep the id for the next steps
   created = requests.post(f"{BASE}/booking", json=booking, headers=JSON, timeout=15)
   assert created.status_code == 200
   booking_id = created.json()["bookingid"]
   # Read
   fetched = requests.get(f"{BASE}/booking/{booking_id}", headers=JSON, timeout=15)
   assert fetched.status_code == 200
   assert fetched.json()["firstname"] == "Asha"
   # Update (needs the token)
   booking["totalprice"] = 200
   auth = {"Cookie": f"token={token}", **JSON}
   updated = requests.put(f"{BASE}/booking/{booking_id}", json=booking, headers=auth, timeout=15)
   assert updated.status_code == 200
   assert updated.json()["totalprice"] == 200
   # Delete, then confirm it is gone
   deleted = requests.delete(f"{BASE}/booking/{booking_id}", headers=auth, timeout=15)
   assert deleted.status_code == 201
   gone = requests.get(f"{BASE}/booking/{booking_id}", headers=JSON, timeout=15) assert
   gone.status_code == 404
def test_update_without_token_is_rejected():
   booking = {
      "firstname": "A", "lastname": "B", "totalprice": 1, "depositpaid": True,
   "bookingdates": {"checkin": "2026-12-01", "checkout": "2026-12-02"},
   }
   response = requests.put(f"{BASE}/booking/1", json=booking, headers=JSON, timeout=15)
   assert response.status_code == 403
Lab08BookingChainTests.cs
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using NUnit.Framework;
[TestFixture]
public class Lab08BookingChainTests
```


## PDF page 56

```text
{
```


## PDF page 57

```text
   private static readonly HttpClient Client = new()
   {
      BaseAddress = new Uri("https://restful-booker.herokuapp.com"),
      Timeout = TimeSpan.FromSeconds(20)
   };
   private static async Task<string> GetTokenAsync()
   {
      var login = new { username = "admin", password = "password123" };
      var response = await Client.PostAsJsonAsync("/auth", login);
      Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
      using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
      return doc.RootElement.GetProperty("token").GetString()!;
   }
   private static HttpRequestMessage Request(
      HttpMethod method, string url, object? body = null, string? token = null)
   {
      var request = new HttpRequestMessage(method, url);
      request.Headers.Add("Accept", "application/json");
      if (token != null) request.Headers.Add("Cookie", $"token={token}");
      if (body != null) request.Content = JsonContent.Create(body);
      return request;
   }
   [Test]
   public async Task CreateReadUpdateDelete_Chain()
   {
      var token = await GetTokenAsync();
      var booking = new
      {
      firstname = "Asha", lastname = "Kumar", totalprice = 150, depositpaid = true,
      bookingdates = new { checkin = "2026-12-01", checkout = "2026-12-05" },
   additionalneeds = "Breakfast"
      };
      // Create, and keep the id
      var created = await Client.SendAsync(Request(HttpMethod.Post, "/booking", booking));
      Assert.That(created.StatusCode, Is.EqualTo(HttpStatusCode.OK));
      using var createdDoc = JsonDocument.Parse(await created.Content.ReadAsStringAsync());
      var id = createdDoc.RootElement.GetProperty("bookingid").GetInt32();
      // Read
      var fetched = await Client.SendAsync(Request(HttpMethod.Get, $"/booking/{id}"));
      Assert.That(fetched.StatusCode, Is.EqualTo(HttpStatusCode.OK));
      // Update (needs the token)
      var changed = new
      {
      firstname = "Asha", lastname = "Kumar", totalprice = 200, depositpaid = true,
bookingdates = new { checkin = "2026-12-01", checkout = "2026-12-05" },
      additionalneeds = "Breakfast"
      };
      var updated = await Client.SendAsync(Request(HttpMethod.Put, $"/booking/{id}", changed,
token));
      Assert.That(updated.StatusCode, Is.EqualTo(HttpStatusCode.OK));
      // Delete, then confirm it is gone
      var deleted = await Client.SendAsync(Request(HttpMethod.Delete, $"/booking/{id}", null,
token));
      Assert.That(deleted.StatusCode, Is.EqualTo(HttpStatusCode.Created));
      var gone = await Client.SendAsync(Request(HttpMethod.Get, $"/booking/{id}"));
      Assert.That(gone.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
   }
}
```


## PDF page 58

```text
pytest.ini
[pytest]
markers =
   smoke: quick checks that the build is alive
   regression: the full regression suite
log_cli = true
log_cli_level = INFO
config.py
import os
BASE_URL = os.getenv("BASE_URL", "https://www.saucedemo.com")
USERNAME = os.getenv("APP_USER", "standard_user")
PASSWORD = os.getenv("APP_PASSWORD", "secret_sauce")
pages/login_page.py
import logging
from playwright.sync_api import Page
import config
log = logging.getLogger(__name__)
class LoginPage:
   def __init__(self, page: Page):
      self.page = page
      self.username = page.get_by_placeholder("Username")
      self.password = page.get_by_placeholder("Password")
      self.login_button = page.get_by_role("button", name="Login")
      self.error = page.locator("[data-test='error']")
   def open(self):
      log.info("Opening %s", config.BASE_URL)
      self.page.goto(config.BASE_URL)
      return self
   def login_as(self, user: str = config.USERNAME, pwd: str = config.PASSWORD):
      log.info("Logging in as %s", user)
      self.username.fill(user)
      self.password.fill(pwd)
      self.login_button.click()
pages/inventory_page.py
from playwright.sync_api import Page
class InventoryPage:
   def __init__(self, page: Page):
      self.page = page
      self.title = page.locator("[data-test='title']")
      self.cart_badge = page.locator("[data-test='shopping-cart-badge']")
      self.cart_link = page.locator("[data-test='shopping-cart-link']")
      self.sort_menu = page.locator("[data-test='product-sort-container']")
   def add_items(self, count: int):
      for _ in range(count):
      self.page.locator("button[data-test^='add-to-cart']").first.click()
      return self
   def sort_by(self, option_value: str):
      self.sort_menu.select_option(option_value)
      return self
```


## PDF page 59

```text
   def prices(self) -> list[float]:
```


## PDF page 60

```text
      texts = self.page.locator("[data-test='inventory-item-price']").all_inner_texts()
      return [float(t.replace("$", "")) for t in texts]
   def open_cart(self):
      self.cart_link.click()
pages/checkout_page.py
from playwright.sync_api import Page
class CheckoutPage:
   def __init__(self, page: Page):
      self.page = page
      self.error = page.locator("[data-test='error']")
      self.complete_header = page.locator("[data-test='complete-header']")
   def start(self):
      self.page.locator("[data-test='checkout']").click()
      return self
   def fill_details(self, first: str, last: str, postal: str):
      self.page.locator("[data-test='firstName']").fill(first)
      self.page.locator("[data-test='lastName']").fill(last)
      self.page.locator("[data-test='postalCode']").fill(postal)
      self.page.locator("[data-test='continue']").click()
      return self
   def finish(self):
      self.page.locator("[data-test='finish']").click()
conftest.py
from pathlib import Path
import pytest
from pages.inventory_page import InventoryPage
from pages.login_page import LoginPage
@pytest.hookimpl(hookwrapper=True)
def pytest_runtest_makereport(item, call):
   """Remember each test's result so a fixture can see whether it failed."""
   outcome = yield
   setattr(item, "rep_" + call.when, outcome.get_result())
@pytest.fixture(autouse=True)
def screenshot_on_failure(request, page):
   yield
   result = getattr(request.node, "rep_call", None)
   if result is not None and result.failed:
      Path("reports").mkdir(exist_ok=True)
      page.screenshot(path=f"reports/{request.node.name}.png")
@pytest.fixture
def inventory(page) -> InventoryPage:
   LoginPage(page).open().login_as()
   return InventoryPage(page)
tests/test_shopping.py
import re
import pytest
from playwright.sync_api import expect
from pages.checkout_page import CheckoutPage
from pages.login_page import LoginPage
```


## PDF page 61

```text
@pytest.mark.smoke
def test_login_opens_products(page):
   LoginPage(page).open().login_as()
   expect(page).to_have_url(re.compile("inventory"))
@pytest.mark.regression
def test_sorting_low_to_high(inventory):
   prices = inventory.sort_by("lohi").prices()
   assert prices == sorted(prices)
@pytest.mark.regression
def test_checkout_completes(page, inventory):
   inventory.add_items(1).open_cart()
   checkout = CheckoutPage(page).start()
   checkout.fill_details("Asha", "Kumar", "600001").finish()
   expect(checkout.complete_header).to_have_text("Thank you for your order!")
Settings.cs
public static class Settings
{
   public static string BaseUrl =>
      Environment.GetEnvironmentVariable("BASE_URL") ?? "https://www.saucedemo.com";
   public static string Browser => Environment.GetEnvironmentVariable("BROWSER") ?? "chrome";
   public static bool Headless => Environment.GetEnvironmentVariable("HEADLESS") == "true";
   public static string User => Environment.GetEnvironmentVariable("APP_USER") ?? "standard_user";
   public static string Password =>
      Environment.GetEnvironmentVariable("APP_PASSWORD") ?? "secret_sauce";
}
InventoryPage.cs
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
      for (int i = 0; i < count; i++) Click(AddButtons);  // the clicked button turns into Remove
      return this;
   }
   public InventoryPage SortBy(string optionValue)
   {
      new SelectElement(WaitVisible(SortMenu)).SelectByValue(optionValue);
      return this;
   }
   public List<decimal> PriceList() =>
      Driver.FindElements(Prices)
           .Select(e => decimal.Parse(e.Text.Replace("$", ""), CultureInfo.InvariantCulture))
           .ToList();
   public string CartCount() => WaitVisible(CartBadge).Text;
   public void OpenCart() => Click(CartLink);
}
CheckoutPage.cs
using OpenQA.Selenium;
```


## PDF page 62

```text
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
TestBase.cs (change the Start method to use your settings)
[SetUp]
public void Start() => Driver = DriverFactory.Create(Settings.Browser, Settings.Headless);
ShoppingTests.cs (smoke and regression categories)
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
      Assert.That(checkout.CompleteHeader(), Is.EqualTo("Thank you for your order!")); }
}
.github/workflows/tests.yml
name: tests
on:
```


## PDF page 63

```text
 push:
 pull_request:
 schedule:
   - cron: "30 20 * * *"   # every night (UTC)
jobs:
smoke:
   runs-on: ubuntu-latest
   steps:
    - uses: actions/checkout@v4
    - uses: actions/setup-python@v5
      with:
        python-version: "3.12"
    - run: pip install -r requirements.txt
    - run: playwright install --with-deps chromium
    - run: pytest -m smoke --tracing retain-on-failure
    - uses: actions/upload-artifact@v4
      if: always()
      with:
        name: smoke-results
        path: |
        test-results/
        reports/
 regression:
   if: github.event_name == 'schedule' || github.event_name == 'pull_request'
   runs-on: ubuntu-latest
   steps:
    - uses: actions/checkout@v4
    - uses: actions/setup-python@v5
      with:
        python-version: "3.12"
    - run: pip install -r requirements.txt
    - run: playwright install --with-deps chromium
    - run: pytest -m regression --tracing retain-on-failure
    - uses: actions/upload-artifact@v4
      if: always()
      with:
        name: regression-results
        path: |
          test-results/
          reports/
.github/workflows/tests.yml
name: tests
on:
push:
pull_request:
schedule:
   - cron: "30 20 * * *"   # every night (UTC)
jobs:
smoke:
   runs-on: ubuntu-latest
   env:
    HEADLESS: "true"
   steps:
    - uses: actions/checkout@v4
    - uses: actions/setup-dotnet@v4
      with:
        dotnet-version: "8.0.x"
    - run: dotnet test --filter "Category=Smoke" --logger "trx"
    - uses: actions/upload-artifact@v4
      if: always()
      with:
        name: smoke-results
        path: |
        **/TestResults/*.trx
        **/*.png
 regression:
   if: github.event_name == 'schedule' || github.event_name == 'pull_request'
```


## PDF page 64

```text
   runs-on: ubuntu-latest
   env:
   HEADLESS: "true"
   steps:
   - uses: actions/checkout@v4
   - uses: actions/setup-dotnet@v4
      with:
        dotnet-version: "8.0.x"
   - run: dotnet test --filter "Category=Regression" --logger "trx" -
   uses: actions/upload-artifact@v4
      if: always()
      with:
        name: regression-results
        path: |
        **/TestResults/*.trx
        **/*.png
```
