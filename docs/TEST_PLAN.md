# Test Plan – AutomationTestStore UI

| | |
|---|---|
| **Application under test** | https://automationteststore.com (public demo store) |
| **Test level / type** | System level, functional UI regression, automated |
| **Version of this plan** | 1.0 – 2026-11-19 |

## 1. Objective

Verify, with automated UI tests, three customer-facing functions of the store:

- **UC-1** – a new customer can register and is logged in afterwards.
- **UC-2** – the registration form rejects a login name whose length is outside the valid range.
- **UC-3** – every product on the *Specials* page is shown with a discount.

The suite must run on Chrome and Firefox, in parallel, be data-driven and log its execution flow.

## 2. Scope

**In scope**

| Area | What is checked |
|---|---|
| Registration (UC-1) | "Login or register" → "I am a new customer" → fill all required fields → account created → *My Account* page with the customer name → header shows "Welcome back &lt;name&gt;" |
| Registration validation (UC-2) | Blank form submit shows the login name error; login name lengths at and around the limits (4, 5, 64, 65) show the error only when out of range |
| Special offers (UC-3) | "Specials" link in the header opens the page; every product on every page of the pagination has an old and a new price, and the new price is lower |
| Browsers | Google Chrome, Mozilla Firefox (latest stable) |

**Out of scope**

- Validation messages of fields other than *Login name*.
- Login of an existing customer, checkout, cart, search.
- Other browsers (Edge, Safari), mobile layouts, accessibility, performance and security testing.
- Deleting the accounts created by UC-1 (the public demo site offers no way to do it).

## 3. Test approach

| Technique | How it is applied |
|---|---|
| **BDD** | Scenarios are written in Gherkin (`Features/*.feature`) with Reqnroll; each use case is one `Scenario Outline`. |
| **Data-driven** | Test data lives in `TestData/testdata.json`. `Examples` tables refer to it by key (`ukCustomer`, `tooShort`, …) and add the `browser` column. |
| **Boundary value analysis** | UC-2 uses the lengths min−1, min, max, max+1 = 4, 5, 64, 65 (valid range 5–64, stored in `testdata.json`). |
| **Equivalence partitioning** | UC-1 uses two customer profiles from different countries/regions (United Kingdom / Greater London, Spain / Madrid). |
| **Cross-browser** | Every scenario row runs once in Chrome and once in Firefox. |
| **Parallel execution** | xUnit runs the three feature classes in parallel; each thread owns its own browser (`DriverManager` singleton with `ThreadLocal`). |
| **Unique data** | Login name and e-mail are generated per run, so UC-1 can be repeated without "already registered" errors. |

**Tools:** .NET 8, xUnit, Reqnroll, Selenium WebDriver 4 (Selenium Manager downloads drivers), FluentAssertions, Serilog. Locators are CSS only; page interaction goes through Page Objects.

## 4. Test cases

| ID | Use case | Title | Test data (key → value) | Expected result |
|---|---|---|---|---|
| TC-01 | UC-1 | Register a UK customer | `ukCustomer` → John Tester, London, United Kingdom / Greater London | "Your account has been created!" page; *My Account* page contains "John"; header contains "Welcome back John" |
| TC-02 | UC-1 | Register a Spanish customer | `spainCustomer` → Lucia Prueba, Madrid, Spain / Madrid | Same as TC-01 with "Lucia" |
| TC-03 | UC-2 | Login name too short | blank form, then `tooShort` → 4 characters | Error "Login name must be alphanumeric only and between 5 and 64 characters!" after the blank submit and after 4 characters |
| TC-04 | UC-2 | Login name at minimum | blank form, then `minLength` → 5 characters | Error after the blank submit; **no** error after 5 characters |
| TC-05 | UC-2 | Login name at maximum | blank form, then `maxLength` → 64 characters | Error after the blank submit; **no** error after 64 characters |
| TC-06 | UC-2 | Login name too long | blank form, then `tooLong` → 65 characters | Error after the blank submit and after 65 characters |
| TC-07 | UC-3 | All specials are discounted | – | Page lists at least one product; each product has an old and a new price; new price < old price, on every page of the pagination |

Each test case runs in **Chrome and Firefox** → 7 cases × 2 browsers = **14 executions**.

Traceability: UC-1 → TC-01, TC-02 · UC-2 → TC-03 … TC-06 · UC-3 → TC-07.

## 5. Test environment

| Item | Value |
|---|---|
| OS | Fedora Linux 45 (any OS with .NET 8 and the browsers works) |
| Runtime | .NET SDK 8 or later (net8.0, rolls forward to a newer runtime) |
| Browsers | Google Chrome (stable), Mozilla Firefox (stable) |
| Drivers | Resolved automatically by Selenium Manager for the installed browser version |
| Configuration | `appsettings.json`; any value can be overridden with an `ATS_` environment variable (e.g. `ATS_Headless=true`) |
| Network | Internet access to automationteststore.com |

## 6. Entry and exit criteria

**Entry**

- The site is reachable and the solution builds without errors or warnings.
- Chrome and Firefox are installed.

**Exit**

- All 14 executions have run.
- 100 % of executions pass, or every failure is analysed and reported as a product defect or a test defect.
- Execution report (`docs/TEST_REPORT.md`) and HTML report are produced.

## 7. Risks and mitigations

| Risk | Impact | Mitigation |
|---|---|---|
| Public demo site is slow or temporarily down | False failures | Explicit waits (10 s) and page-reload waits; one retry when the home page does not load; screenshot of every failure; re-run before reporting a defect |
| Site content changes (number of specials, texts) | Assertions become wrong | Assertions check rules (old > new price, error only out of range), not fixed counts |
| Specials span several pages | Products on later pages are not checked | `SpecialsPage` follows the ">" pagination link until the last page (verified manually with `limit=4`) |
| Stale browser driver installed on the machine | Browser does not start | Selenium Manager is forced to ignore drivers on `PATH` and use the matching one |
| Parallel runs sharing one browser | Flaky, mixed-up steps | One WebDriver per thread; one browser per scenario |
| UC-1 creates real accounts on every run | Test data grows on the public site | Unique generated login names; accepted, as the site cannot delete accounts |

## 8. Deliverables

- Source code of the test solution and `README.md` (task description, how to run).
- This test plan.
- Execution report `docs/TEST_REPORT.md`.
- HTML report generated on every run: `AutomationTestStore.Tests/bin/Debug/net8.0/reports/reqnroll_report.html` (a copy of the reported run is in `docs/execution-report.html`).
- Execution log: `AutomationTestStore.Tests/bin/Debug/net8.0/logs/run-<timestamp>.log`.
