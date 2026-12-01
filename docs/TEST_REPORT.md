# Test Execution Report – AutomationTestStore UI

| | |
|---|---|
| **Test plan** | [TEST_PLAN.md](TEST_PLAN.md) |
| **Run date** | 2026-11-25, 22:09:32 – 22:11:16 (local time); the code in this repository, except the 50-page safety limit in `SpecialsPage`, added on 2026-11-26 (UC-3 was run again after it: 2 of 2 passed) |
| **Command** | `ATS_Headless=true dotnet test` |
| **Result** | ✅ **PASSED** – 14 of 14 executions passed |

## 1. Summary

| Metric | Value |
|---|---|
| Executions planned / run | 14 / 14 |
| Passed | 14 (100 %) |
| Failed | 0 |
| Skipped | 0 |
| Product defects found | 0 |
| Wall-clock duration | 1 min 44 s |
| Sum of test durations | 2 min 59 s (179.0 s) |
| Parallel speed-up | ≈ 1.7× (3 feature classes running at the same time) |

| Use case | Executions | Passed | Failed |
|---|---|---|---|
| UC-1 Account registration | 4 | 4 | 0 |
| UC-2 Registration form validation | 8 | 8 | 0 |
| UC-3 Special offers | 2 | 2 | 0 |
| **Total** | **14** | **14** | **0** |

## 2. Environment

| Item | Value |
|---|---|
| OS | Fedora Linux 45 (kernel 7.3.5) |
| .NET SDK | 10.0.115 (project targets net8.0) |
| Chrome | 156.0.8078.79, headless |
| Firefox | 161.0, headless |
| Frameworks | xUnit 2.9.3, Reqnroll 3.3.4, Selenium 4.53.0, FluentAssertions 7.2.0, Serilog 4.4.0 |
| Site | https://automationteststore.com |

## 3. Results by test case

| ID | Title | Data | Chrome | Firefox |
|---|---|---|---|---|
| TC-01 | Register a UK customer | `ukCustomer` | ✅ 14.7 s | ✅ 21.4 s |
| TC-02 | Register a Spanish customer | `spainCustomer` | ✅ 14.5 s | ✅ 13.3 s |
| TC-03 | Login name too short | 4 chars | ✅ 10.3 s | ✅ 9.5 s |
| TC-04 | Login name at minimum | 5 chars | ✅ 38.4 s ¹ | ✅ 8.6 s |
| TC-05 | Login name at maximum | 64 chars | ✅ 9.4 s | ✅ 8.6 s |
| TC-06 | Login name too long | 65 chars | ✅ 8.8 s | ✅ 8.9 s |
| TC-07 | All specials are discounted | – | ✅ 5.5 s | ✅ 7.1 s |

¹ The home page did not load within 30 s; `HomePage.Open()` retried once and the test passed (see the log line "retrying once").

## 4. Evidence from the execution log

| Check | Observed value |
|---|---|
| UC-1 *My Account* heading | `MY ACCOUNT John` / `MY ACCOUNT Lucia` (both browsers) |
| UC-1 header | contains `Welcome back John` / `Welcome back Lucia` |
| UC-2 error text (4 and 65 chars, and blank form) | `Login name must be alphanumeric only and between 5 and 64 characters!` |
| UC-2 error text (5 and 64 chars) | empty – no length error |
| UC-3 products found | 8 products on 1 page, all with old and new price, new price lower |
| Parallelism | UC-1, UC-2 and UC-3 started at the same millisecond (22:09:32.267) on threads T19, T13, T20, each with its own browser |

Full step-by-step details: [execution-report.html](execution-report.html) (Reqnroll HTML report, 218 steps, all passed).

## 5. Defects

No product defects were found.

## 6. Observations

1. **Greeting uses the first name.** The task says "Welcome back &lt;your_username&gt;", but the site greets with the customer's *first name*, both in the header and on the *My Account* page. The tests check the first name from the test data.
2. **A confirmation page comes first.** After registration the site shows "Your account has been created!"; *My Account* opens after clicking *Continue*. The scenario includes this step.
3. **Specials fit on one page today.** The pagination path was verified in Chrome and Firefox with `limit=4` (2 pages of 4 products), but this run had a single page of 8 products.
4. **No real speed difference between browsers.** Chrome took 102 s in total and Firefox 77 s, but 30 s of Chrome's time is the home-page retry in TC-04; without it the two are close. No functional difference.
5. **Test data on the public site.** This run created 4 new customer accounts with generated login names.
6. **Page-load timeouts in earlier runs.** On 23–24 November, before the retry existed, 3 of 10 full runs had such timeouts (5 test executions, both browsers), always while opening the home page; no assertion failed. The likely cause is in observation 7. The limit can be raised for one run with `ATS_PageLoadTimeoutSeconds=60`.
7. **Retry, screenshots and the 503 (25 November).** Opening the home page is now retried once, and a failed scenario saves a screenshot. In 7 full runs, the retry recovered one real time-out, and 3 runs had one failure each, always after a form was sent: in 2 of them the screenshot shows the store answering *503 Service Unavailable*; the third (19:52, before screenshots were added) failed at the same point. No assertion of the tests failed. Those 7 runs came back to back (about 2 minutes apart), right after a script that loaded the home page 180 times; no other test run was using the store at the same time. Three later runs, alone and 3 minutes apart, passed 14/14 (this report is the third; it used the one retry), so the 503 most likely came from our own request rate on the public store.

## 7. Conclusion

All planned scenarios for UC-1, UC-2 and UC-3 passed in Chrome and Firefox, run in parallel, with data taken from `testdata.json` and the execution traced in the Serilog log. The exit criteria of the test plan are met.
