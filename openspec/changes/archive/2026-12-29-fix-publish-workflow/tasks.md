# Tasks

## 1. Workflow

- [x] 1.1 In `.github/workflows/publish-packages.yml`, change the Pack step to `dotnet pack src -c Release --no-build -o ./artifacts`.
- [x] 1.5 Add `<IncludeSymbols>true</IncludeSymbols>` to `src/BitHelp.Core.Validation.csproj`.
- [x] 1.2 Update the push step to also push `./artifacts/*.snupkg`, keeping `--skip-duplicate` and the `NuGet/login` API key.
- [x] 1.3 In the same workflow, change `actions/checkout@v4` to `@v5` and `actions/setup-dotnet@v4` to `@v5`.
- [x] 1.4 Keep CRLF line endings and UTF-8 with BOM when editing.

## 2. Verification

- [x] 2.1 Run `dotnet pack src -c Release -o <temp dir>` locally and confirm one `.nupkg` and one `.snupkg` are produced.
- [ ] 2.2 Run the "Build & Publish packages" workflow after bumping the version (1.1.2) and confirm both packages appear on nuget.org and the Node 20 warning is gone.

## 3. Manual cleanup (outside the repo)

- [ ] 3.1 Delete the unused `API_KEY_NUGET` repository secret in GitHub settings.
