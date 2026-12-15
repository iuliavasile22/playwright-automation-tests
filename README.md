# playwright-automation-tests

Automated tests for automationexercise.com
built with Playwright (.NET/C#) and NUnit.

## How to Run

```powershell
dotnet restore
dotnet test
```

### BDD scenarios (Reqnroll)

Feature files live in `MyPlaywrightTests/Features`, step definitions in `StepDefinitions`,
and browser hooks in `Hooks`. They run with `dotnet test` alongside the other tests.

Run only the scenarios (every feature is tagged `@bdd`):

```powershell
dotnet test --filter "TestCategory=bdd"
```

The browser opens headed by default. To run headless, set `HEADLESS` in the PowerShell session:

```powershell
$env:HEADLESS = "1"
dotnet test --filter "TestCategory=bdd"
```

To go back to headed, set it to `"0"` or remove it:

```powershell
$env:HEADLESS = "0"
Remove-Item Env:HEADLESS
```

If `HEADLESS` is not set and `CI=true`, the scenarios run headless.

### API tests

API tests live in `MyPlaywrightTests/Api` and send HTTP requests directly with Playwright's `APIRequestContext`.
They cover the products, brands, search and login endpoints, including error responses.

Run only the API tests:

```powershell
dotnet test --filter "TestCategory=api"
```

The API tests don't use a browser, but one still opens during the run because the BDD `[BeforeTestRun]` hook
starts it for every test run. Set `HEADLESS` to `"1"` (see above) to hide it.

The valid login test creates its own account through the API and deletes it afterwards. If the cleanup fails,
the test result doesn't change and a warning with the account's email is logged. To see it, add `--logger "console;verbosity=normal"`.

The tests run against the live site, so they can occasionally fail when it is overloaded (for example with HTTP 503).

## AI-Assisted Workflow

The BDD layer and the API tests were built with **Claude Code**, using a spec-first, review-gated approach:

1. **Explore:** before writing code, Claude Code called the real endpoints and compared the responses with the documentation.
2. **Spec:** expected behavior is written down precisely: Gherkin scenarios (`Features/*.feature`) with exact messages, and constrained prompts for the API tests (no changes to existing tests, no new packages, no exact data counts).
3. **Generate:** Claude Code generated the hooks, step definitions and API tests.
4. **Review:** I reviewed every change before committing, and broke assertions on purpose to prove they can fail.

Examples of issues caught during exploration and review:

- **The API returns HTTP 200 even for errors**, with the real code only in the JSON body ([#4](https://github.com/iuliavasile22/playwright-automation-tests/issues/4)). Instead of writing tests that expect this defect, the tests assert the documented `responseCode`, and an ignored known-bug test expects the correct HTTP status.
- Undefined BDD steps were reported as _inconclusive_, so a broken scenario still produced a green run. I configured `reqnroll.json` so they fail.
- A spec step was too vague ("I should see the incorrect credentials error"). I rewrote it to state the exact message.
- An existing contact form check was a false positive: it matched JavaScript source code, not a server confirmation ([#2](https://github.com/iuliavasile22/playwright-automation-tests/issues/2)).
- A locator embedded its own expected text, mixing locating with asserting (planned for refactoring).

See [PR #1](https://github.com/iuliavasile22/playwright-automation-tests/pull/1) for the BDD review notes.

## Known Issues Found

| #                                                                           | Issue                                                                                                            | Status                                                 |
| --------------------------------------------------------------------------- | ---------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------ |
| [#2](https://github.com/iuliavasile22/playwright-automation-tests/issues/2) | Contact form success message is shown client-side before the server responds and disappears after page reload    | Open; covered by an ignored test (`KnownBug` category) |
| [#4](https://github.com/iuliavasile22/playwright-automation-tests/issues/4) | API returns HTTP 200 for error responses; the real error code (400, 404, 405) is only in the JSON `responseCode` | Open; covered by an ignored test (`KnownBug` category) |

## Documentation

See the [test plan](docs/test-plan.pdf) for scope, risks, priorities and test cases.
