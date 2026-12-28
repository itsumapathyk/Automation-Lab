# Automation-Lab`r`n`r`nIt has samples of Playwright, Python, Selenium, C#.

Runnable companion examples for Umapathy K's *Manual to Automation Job-Ready Pack*.

This repository has two runnable starter projects:

- `python-playwright/` — Python, Playwright, pytest and page objects.
- `csharp-selenium/` — C#, Selenium WebDriver and NUnit.
- `docs/source-code-extracts/` — code examples transcribed from the book's practice labs, code library and cheat sheets, with original PDF page markers.

The runnable projects are clean, organized versions of the framework starter examples. The source extracts preserve broader examples from the book; review those carefully because PDF page breaks can split code lines.

## Run the Python project

```powershell
cd python-playwright
python -m venv .venv
.venv\Scripts\Activate.ps1
python -m pip install -r requirements.txt
playwright install chromium
pytest
```

Set `BASE_URL`, `APP_USER`, and `APP_PASSWORD` to point at an authorized test environment. Defaults target the public SauceDemo demo app and its published demo credentials.

## Run the C# project

```powershell
cd csharp-selenium
dotnet restore
dotnet test
```

Chrome is the default browser. Set `HEADLESS=true` for headless mode; set `BROWSER` to `chrome`, `edge`, or `firefox`.

## Copyright

Copyright © 2026 Umapathy K. All rights reserved. No open-source license is granted. Do not copy, redistribute, or use this code in another product without the author's permission.

