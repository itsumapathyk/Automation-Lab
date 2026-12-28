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

    def prices(self) -> list[float]:
        texts = self.page.locator("[data-test='inventory-item-price']").all_inner_texts()
        return [float(text.replace("$", "")) for text in texts]

    def open_cart(self):
        self.cart_link.click()
        return self
