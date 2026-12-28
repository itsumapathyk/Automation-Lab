from pathlib import Path

import pytest
from pages.inventory_page import InventoryPage
from pages.login_page import LoginPage


@pytest.hookimpl(hookwrapper=True)
def pytest_runtest_makereport(item, call):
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
