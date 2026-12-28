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
        return self
