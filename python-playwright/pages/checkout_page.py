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
        return self
