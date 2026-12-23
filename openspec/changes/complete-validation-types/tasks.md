## 1. ValidationType and ValidationMessage

- [x] 1.1 Reorder `ValidationType` so `Unauthenticated`, `Forbidden` and `Empty` come after `Info`, preserving 1.0.0 values; write a specific XML doc comment for each member
- [x] 1.2 Rewrite `ValidationMessage.IsTypeError` with an explicit list of error types
- [x] 1.3 Make `Code` follow `Type` unless set explicitly (including the protected constructor); make `ToCode` static; check `Clone`/equality handle the code
- [x] 1.4 Add tests in `test/ValidationMessageTest/` for numeric values, `IsTypeError` for every member, `Code` for every member, `Code` after `Type` change, and explicit code preserved

## 2. ValidationNotification API

- [ ] 2.1 Add `AddUnauthenticated`, `AddForbidden` and `AddEmpty` (three overloads each) in `src/ValidationNotification.cs`
- [ ] 2.2 Add `HasUnauthenticatedNotification`, `HasForbiddenNotification` and `HasEmptyNotification` (both source kinds) in `src/Extends/HasNotificationExt.cs`
- [ ] 2.3 Add tests in `test/ValidationNotificationTest/` and `test/ExtendsTest/` following the existing `AddUnauthorizedTest` and Has-notification tests, including `IsValid` with `Empty`

## 3. Coverage of the branch features

- [ ] 3.1 Add tests for `InheritItemNotifications`/`InheritItemsNotifications` with null child, null collection and collection with null items

## 4. Release and cleanup

- [ ] 4.1 Bump `<Version>` to 1.1.0 in `src/BitHelp.Core.Validation.csproj`
- [ ] 4.2 Add a "Release 1.1.0" section to `RELEASES.md` and update "Latest releases" in `README.md`
- [ ] 4.3 Run `dotnet build --no-restore` and `dotnet test --no-build`; confirm all tests pass
