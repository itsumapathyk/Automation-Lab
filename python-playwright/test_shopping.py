import re

import pytest
from playwright.sync_api import expect

from pages.checkout_page import CheckoutPage
from pages.inventory_page import InventoryPage
from pages.login_page import LoginPage


@pytest.mark.smoke
def test_login_opens_products(page):
    LoginPage(page).open().login_as()
    expect(page).to_have_url(re.compile("inventory"))
    expect(page.locator("[data-test='title']")).to_have_text("Products")


@pytest.mark.regression
def test_sorting_low_to_high(inventory: InventoryPage):
    prices = inventory.sort_by("lohi").prices()
    assert prices == sorted(prices)


@pytest.mark.regression
def test_checkout_completes(page, inventory: InventoryPage):
    inventory.add_items(1).open_cart()
    checkout = CheckoutPage(page).start()
    checkout.fill_details("Asha", "Kumar", "600001").finish()
    expect(checkout.complete_header).to_have_text("Thank you for your order!")
