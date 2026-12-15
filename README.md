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

## AI-Assisted Workflow

The BDD layer was built with **Claude Code**, using a spec-first approach:

1. **Spec:** scenarios are written in Gherkin (`Features/*.feature`) and state the exact expected behavior.
2. **Generate:** Claude Code generated the hooks and step definitions from the spec and a constrained prompt (pinned versions, no changes to existing tests).
3. **Review:** I reviewed every change before committing, and broke assertions on purpose to prove they can fail.

Examples of issues caught during review:

- Undefined steps were reported as _inconclusive_, so a broken scenario still produced a green run. I configured `reqnroll.json` so they fail.
- A spec step was too vague ("I should see the incorrect credentials error"). I rewrote it to state the exact message.
- A locator embedded its own expected text, mixing locating with asserting (planned for refactoring).
- An existing contact form check was a false positive: it matched JavaScript source code, not a server confirmation ([#2](https://github.com/iuliavasile22/playwright-automation-tests/issues/2)).

See [PR #1](https://github.com/iuliavasile22/playwright-automation-tests/pull/1) for the full review notes.

## Known Issues Found

| #                                                                           | Issue                                                                                                         | Status                                                 |
| --------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------ |
| [#2](https://github.com/iuliavasile22/playwright-automation-tests/issues/2) | Contact form success message is shown client-side before the server responds and disappears after page reload | Open; covered by an ignored test (`KnownBug` category) |
| [#4](https://github.com/iuliavasile22/playwright-automation-tests/issues/4) | API returns HTTP 200 for error responses; the real error code (400, 404, 405) is only in the JSON `responseCode` | Open; covered by an ignored test (`KnownBug` category) |

## Documentation

See the [test plan](docs/test-plan.pdf) for scope, risks, priorities and test cases.
