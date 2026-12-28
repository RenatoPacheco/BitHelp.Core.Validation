# Proposal

## Why

The suite has 1029 passing tests, but coverage is 99.27% of lines and 96.89% of branches. The remaining gaps are public API and argument guards that no test exercises (for example `ValidationNotification.SetLastMessage`, `RegisterError`, and the constructor guards of `BetweenEnumIsValidAttribute` and `RangeItemsIsValidAttribute`), so regressions there would go unnoticed.

## What Changes

- Add tests so every line is covered and every branch is covered in the three groups below. No behavior changes.
- **Group A, untested API**:
  - `ValidationNotification`: `SetLastMessage` guards (null message, blank display name), `Add(ValidationNotification)`, `AddNotFound<T, P>`, `AnyTypeError`, `RemoveAtReference<T, P>`, and the null-reference branches of `RemoveAtReference(string)`.
  - `ISelfValidationExt.RegisterError(source, data, text)`: the overload that takes a format string.
  - `TryParse`: the `ToEnum(type, value, out output)` overload without `ignoreCase`, and `ToDate` with a `DateTime` value and with a null value.
- **Group B, attribute guards**:
  - `BetweenEnumIsValidAttribute`: `type` null or not an enum, `options` null or empty, an option of a different enum type.
  - `RangeItemsIsValidAttribute`: `maximum == minimum`.
  - `SingletonItemsIsValidAttribute`: a list that contains null items.
- **Group C, `Extends` branches**: the path where an error already exists for the same `Reference` (null reference, different casing) in `RequiredIsValid`, `RequiredIfOtherIsNullIsValid` and `RequiredIfOtherNotNullIsValid`.
- Out of scope: the `IgnoreEmpty` branch of `BaseIsValidAttribute.IsValid`. No attribute in `src/` sets `IgnoreEmpty` to `true`, so it cannot be reached through the public API. It stays uncovered, and `src/` is not modified, so total branch coverage stays below 100%.

## Capabilities

### New Capabilities

None. Tests only, no spec-level behavior changes.

### Modified Capabilities

None. This change sets `skip_specs: true` in its `.openspec.yaml`.

## Impact

- Tests only: `test/ValidationNotificationTest/`, `test/ExtendsTest/`, `test/NotationsTest/`, plus new test files for `TryParse` and `ISelfValidationExt`, which have none today.
- No changes in `src/`, no version bump, no release notes.
- Verification: `./buildReport.sh` (or the XPlat coverage run) must show 100% line coverage and no partial branch in groups A to C.
