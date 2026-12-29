# Proposal

## Why

The "Build & Publish packages" workflow was migrated from a long-lived API key (`API_KEY_NUGET`) to NuGet trusted publishing (OIDC via `NuGet/login`). The publish now succeeds, but the workflow still has loose ends: symbol packages (`.snupkg`) are never pushed, `dotnet pack` runs against the whole solution instead of the library, `actions/checkout` and `actions/setup-dotnet` trigger the Node.js 20 deprecation warning, and the obsolete `API_KEY_NUGET` secret is still around.

## What Changes

- Set `IncludeSymbols=true` in `src/BitHelp.Core.Validation.csproj` so pack actually emits the `.snupkg` (it was missing), and push it together with the `.nupkg` in the publish step.
- Pack only the library project (`dotnet pack src`) so the test project is never a pack candidate.
- Upgrade `actions/checkout` and `actions/setup-dotnet` in `publish-packages.yml` from `@v4` to `@v5` (both tags confirmed to exist; newer `@v6` exists but is out of scope).
- Manual follow-up outside the repo: delete the unused `API_KEY_NUGET` repository secret.

## Capabilities

### New Capabilities
<!-- None: CI tooling only, no library behavior changes. -->

### Modified Capabilities
<!-- None. This change sets `skip_specs: true`. -->

## Impact

- `.github/workflows/publish-packages.yml` only.
- No change to library code, tests, package version or public API.
- Non-goals: bumping `<Version>`, changing the trust policy, touching `build.yml` or `integration-tests.yml` (they use older action versions, to be handled separately if desired).
