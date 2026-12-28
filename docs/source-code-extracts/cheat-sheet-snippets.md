# Cheat sheet code snippets

Extracted from the author-provided PDF. Original page numbers are retained. Review code blocks and page-break joins before running.


## PDF page 74

```text
                 import re
                 from playwright.sync_api import Page, expect
                 def test_title(page: Page):
                    page.goto("https://example.com")
                    expect(page).to_have_title(re.compile("Example"))
                 page.get_by_role("button", name="Submit")
                 page.get_by_label("Email")
                 page.get_by_text("Welcome")
                 page.get_by_placeholder("Search")
                 page.get_by_test_id("login")
                 locator.click()   locator.fill("text")
                 locator.check()   locator.hover()
                 locator.select_option("India")
                 locator.press("Enter")
                 expect(locator).to_be_visible()
                 expect(locator).to_have_text("Done")
                 expect(locator).to_have_count(3)
                 expect(page).to_have_url(re.compile("/home"))
                 with page.expect_popup() as info:
                 page.get_by_text("Open").click()
                 new_page = info.value
                 with page.expect_download() as d:
                 page.get_by_text("Export").click()
                 d.value.save_as("file.csv")
                 page.set_input_files("#file", "report.pdf")
                 page.frame_locator("#myframe").get_by_role("button").click()
                 page.route("**/api/items",
                 lambda route: route.fulfill(json={"items": []}))
                 pytest --headed
                 pytest --browser firefox
                 pytest --tracing on
                 pytest -n 4        (needs pytest-xdist)
                 playwright codegen https://example.com
                 playwright show-trace trace.zip
                     git init        git clone <url>
                     git status       git diff
                     git add .        git commit -m "clear message"
                     git switch -c feature-login
                     git switch main
                     git pull
                     git push origin feature-login
                     git merge feature-login
                     git log --oneline
                     git stash      git stash pop
                     git restore <file>
                     #login   (CSS)      //*[@id='login']   (XPath)
                     input[name='q']      //input[@name='q']
```


## PDF page 75

```text
                     [data-testid='submit']      //*[@data-testid='submit']
                     .card      //div[contains(@class,'card')]
                     .card > a      //div[@class='card']/a
                     ul li:nth-child(2)      (//ul/li)[2]
                     (XPath only)  //button[normalize-space()='Login']
                     //td[text()='Alice']/following-sibling::td[1]
                     //span[text()='Name']/parent::label
```
