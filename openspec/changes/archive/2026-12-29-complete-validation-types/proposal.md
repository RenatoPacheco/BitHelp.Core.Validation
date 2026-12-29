# Proposal

## Why

The `fix-error` branch inserted `Unauthenticated` and `Forbidden` in the middle of `ValidationType` and appended `Empty`. This renumbered `NotFound`, `Alert`, `Success` and `Info` relative to the published 1.0.0, which breaks consumers that persist the enum as an integer. `IsTypeError` also depends on enum order (`<= NotFound`), and the new types have no `Add*`/`Has*Notification` API. `ValidationMessage.Code` is computed only in the constructors, so it goes stale when `Type` is changed.

## What Changes

- Reorder `ValidationType` so existing members keep their 1.0.0 numeric values (`Fatal`=0 ... `Info`=6) and the new members (`Unauthenticated`, `Forbidden`, `Empty`) are appended after `Info`.
- Rewrite `ValidationMessage.IsTypeError` to use an explicit list of error types instead of an ordering comparison.
- Keep `ValidationMessage.Code` consistent with `Type`, including when `Type` is assigned after construction and for messages created through the protected constructor (for example deserialized data).
- Add `AddUnauthenticated`, `AddForbidden` and `AddEmpty` to `ValidationNotification`, following the existing overload pattern (message, expression with `object`, expression with `P`).
- Add `HasUnauthenticatedNotification`, `HasForbiddenNotification` and `HasEmptyNotification` to `HasNotificationExt`, for both `ISelfValidation` and `ValidationNotification`.
- Give each `ValidationType` member a specific XML doc comment instead of the generic text.
- Bump `<Version>` to 1.1.0 and update `RELEASES.md` and `README.md` ("Latest releases") with the features of this branch (`ValidationCode`, `ValidationMessage.Code`, `InheritItemNotifications`/`InheritItemsNotifications`, new types and methods).
- Remove the empty `openspec/changes/restore-unauthenticated-type/` folder, superseded by this change.

No **BREAKING** changes remain relative to 1.0.0: the numeric values of existing members are preserved and everything else is additive.

## Capabilities

### New Capabilities
- `validation-type`: The set of `ValidationType` values, their stable numeric values, which of them are errors, and the HTTP-like `ValidationCode` mapped to each type and kept in sync with `ValidationMessage.Type`.
- `validation-notification`: The `ValidationNotification` and `HasNotificationExt` API for adding and querying messages of each `ValidationType`, including the new types.

### Modified Capabilities

None. `openspec/specs/` has no existing capabilities.

## Impact

- `src/ValidationType.cs`, `src/ValidationMessage.cs`, `src/ValidationNotification.cs`, `src/Extends/HasNotificationExt.cs`.
- Tests in `test/ValidationMessageTest/`, `test/ValidationNotificationTest/` and `test/ExtendsTest/`.
- `src/BitHelp.Core.Validation.csproj`, `RELEASES.md`, `README.md`.
- Consumers with an exhaustive `switch` over `ValidationType` may see unhandled new values; this is the normal cost of adding enum members.
