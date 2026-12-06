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

## Known Issues Found

| #                                                                           | Issue                                                                                                         | Status                                                 |
| --------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------ |
| [#2](https://github.com/iuliavasile22/playwright-automation-tests/issues/1) | Contact form success message is shown client-side before the server responds and disappears after page reload | Open; covered by an ignored test (`KnownBug` category) |

## Documentation

## Documentation

See the [test plan](docs/test-plan.pdf) for scope, risks, priorities and test cases.
