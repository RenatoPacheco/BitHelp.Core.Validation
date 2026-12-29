# Design

## Context

`publish-packages.yml` runs on `workflow_dispatch`, uses `environment: release` and `id-token: write`, and authenticates through `NuGet/login` (pinned by SHA) with the `NUGET_USER` secret. Publishing works. The pack step runs at the solution root and the push glob is `./artifacts/*.nupkg`.

## Decisions

- **Pack the library only**: `dotnet pack src -c Release --no-build -o ./artifacts`. Avoids depending on the test project being `IsPackable=false`. `-o` already overrides `PackageOutputPath` (`../nuget`) from the csproj; that is harmless and kept.
- **Push symbols**: the csproj had `SymbolPackageFormat=snupkg` but no `IncludeSymbols`, so pack emitted only the `.nupkg` (found by running pack locally). Add `<IncludeSymbols>true</IncludeSymbols>` to `src/BitHelp.Core.Validation.csproj`, then push both `./artifacts/*.nupkg` and `./artifacts/*.snupkg` with two push commands. Keep `--skip-duplicate`.
- **Action versions**: move `actions/checkout` and `actions/setup-dotnet` from `@v4` to `@v5`, which targets Node.js 24 (tags verified on GitHub). `@v6` also exists but is not adopted to keep the jump minimal. `NuGet/login` stays pinned by SHA.
- **Keep the debug step**: it helps diagnose trust policy mismatches; removal is optional and out of scope.

## Risks

- A newer `setup-dotnet` major might change `dotnet-version` handling; mitigated by running the workflow once after the change.
- `--skip-duplicate` makes a repeated version look like success; the version must still be bumped before publishing.
