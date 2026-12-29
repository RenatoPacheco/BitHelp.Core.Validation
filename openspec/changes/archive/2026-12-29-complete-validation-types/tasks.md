## 1. ValidationType and ValidationMessage

- [x] 1.1 Reorder `ValidationType` so `Unauthenticated`, `Forbidden` and `Empty` come after `Info`, preserving 1.0.0 values; write a specific XML doc comment for each member
- [x] 1.2 Rewrite `ValidationMessage.IsTypeError` with an explicit list of error types
- [x] 1.3 Make `Code` follow `Type` unless set explicitly (including the protected constructor); make `ToCode` static; check `Clone`/equality handle the code
- [x] 1.4 Add tests in `test/ValidationMessageTest/` for numeric values, `IsTypeError` for every member, `Code` for every member, `Code` after `Type` change, and explicit code preserved

## 2. ValidationNotification API

- [x] 2.1 Add `AddUnauthenticated`, `AddForbidden` and `AddEmpty` (three overloads each) in `src/ValidationNotification.cs`
- [x] 2.2 Add `HasUnauthenticatedNotification`, `HasForbiddenNotification` and `HasEmptyNotification` (both source kinds) in `src/Extends/HasNotificationExt.cs`
- [x] 2.3 Add tests in `test/ValidationNotificationTest/` and `test/ExtendsTest/` following the existing `AddUnauthorizedTest` and Has-notification tests, including `IsValid` with `Empty`

## 3. Coverage of the branch features

- [x] 3.1 Add tests for `InheritItemNotifications`/`InheritItemsNotifications` with null child, null collection and collection with null items

## 4. Release and cleanup

- [x] 4.1 Bump `<Version>` to 1.1.0 in `src/BitHelp.Core.Validation.csproj`
- [x] 4.2 Add a "Release 1.1.0" section to `RELEASES.md` and update "Latest releases" in `README.md`
- [x] 4.3 Run `dotnet build --no-restore` and `dotnet test --no-build`; confirm all tests pass

## 5. SonarCloud analysis workflow

- [x] 5.1 In `.github/workflows/integration-tests.yml`, job `analyze`: add `actions/setup-dotnet` with `7.0.x` before the build, since `windows-latest` may not ship the .NET 7 runtime required by the `net7.0` test project
- [x] 5.2 In the same job, run `dotnet test --configuration Release --no-build` so the tests reuse the Release build analyzed by Sonar instead of rebuilding in Debug
- [x] 5.3 In the same job, read the token from `$env:SONAR_TOKEN` in the `begin` and `end` commands instead of interpolating `secrets.SONAR_TOKEN`
- [x] 5.4 Fix the "Integration Tests" sentence in `AGENTS.md`: the workflow also uses Codecov and SonarCloud with repository secrets
- [ ] 5.5 Re-validate the workflow file (YAML syntax) and keep the release commit (version 1.1.0) only after this fix

## 6. Additional test coverage and API parity

- [x] 6.1 Mark the `GetReference`/`GetDisplay` helpers as `static` in the `Add*Test` files flagged by Sonar (CA1822)
- [x] 6.2 Add `ValidationCode` tests (HTTP numeric values, display names, unique values within HTTP ranges)
- [x] 6.3 Add `Code` and default-message assertions to `AddUnauthenticatedTest`, `AddForbiddenTest` and `AddEmptyTest`
- [x] 6.4 Add `AddUnauthenticatedNotification`, `AddForbiddenNotification` and `AddEmptyNotification` to `AddNotificationExt`, with tests
