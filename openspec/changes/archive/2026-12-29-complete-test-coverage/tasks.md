# Tasks

## 1. Group A: untested API

- [x] 1.1 Add tests in `test/ValidationNotificationTest/` for `SetLastMessage` (null message, `null`/`""`/whitespace display name throw `ArgumentNullException`; valid call sets `LastMessage` and `LastDisplayName`) and `Add(ValidationNotification)` (messages are concatenated); verify with `dotnet test --filter "FullyQualifiedName~ValidationNotificationTest"`
- [x] 1.2 Add tests for `AddNotFound<T, P>` and `AnyTypeError` (true for an error type, false for non-error types and for an empty notification), following `AddNotFoundTest`; verify the tests pass
- [x] 1.3 Add tests in `ExtendsTest/RemoveAtReferenceExtTest.cs` for `RemoveAtReference<T, P>` and for `RemoveAtReference(string)` with a null reference and with messages whose `Reference` is null; verify the remaining messages are the expected ones
- [x] 1.4 Create `test/Utilities/ISelfValidationExtTest.cs` covering `RegisterError(source, data, text)`: message is formatted with `data.Display`, uses `data.Reference`, and sets `LastMessage`/`LastDisplayName`; verify the tests pass
- [x] 1.5 Create `test/Helpers/TryParseTest.cs` covering `ToEnum(type, value, out output)` (valid, invalid and null values) and `ToDate` with a `DateTime` value, a parsable string, an unparsable string and null; verify the tests pass

## 2. Group B: attribute guards

- [x] 2.1 Add `BetweenEnumIsValidAttribute` constructor tests: null type, non-enum type, null options, empty options, option of a different enum type, each throwing `ArgumentException` with the expected `ParamName`; verify the tests pass
- [x] 2.2 Add a `RangeItemsIsValidAttribute` constructor test for `maximum == minimum` (and keep the existing `<` cases); verify it throws `ArgumentException`
- [x] 2.3 Add `SingletonItemsIsValidExtTest` cases for a list with null items (valid, and with a duplicate beside a null) and for a value that is not an `IList` or has one item; verify the tests pass

## 3. Group C: Required* extension branches

- [x] 3.1 Add cases to `RequiredIsValidExtTest`, `RequiredIfOtherIsNullIsValidExtTest` and `RequiredIfOtherNotNullIsValidExtTest` where an error already exists for the same reference (exact, different casing, and null reference), asserting no second message is added; verify the tests pass

## 4. Coverage verification

- [x] 4.1 Run `dotnet build --no-restore` and `dotnet test --no-build`; confirm all tests pass
- [x] 4.2 Run the coverage collector (`./buildReport.sh` or `dotnet test --collect:"XPlat Code Coverage"`) and confirm 100% line coverage and no partial branch in groups A to C. The only branch left uncovered is `BaseIsValidAttribute.IsValid` (`IgnoreEmpty`)
