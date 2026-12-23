# Design

## Context

See proposal.md for the gaps. The test project is xUnit on `net7.0` with modern C# (target-typed `new()`, implicit usings off) and one test class per validator or API (`ExtendsTest/`, `ValidationNotificationTest/`). Test helpers live in `test/Resources/` (`SingleValues`, `ParentModel`, `ChildModel`, `EnumValue`, `EnumDiffValue`). Nothing in `test/` covers `TryParse` or `ISelfValidationExt`, and `test/NotationsTest/` has only the `Compare*` and `RequiredIfOtherNotNull` attribute tests.

Coverage is measured with the Coverlet collector (`--collect:"XPlat Code Coverage"`), which writes a Cobertura file per run. `buildReport.sh` runs it and generates an HTML report.

## Goals / Non-Goals

**Goals:**
- Reach 100% line coverage and no partial branch in groups A, B and C.
- Make each gap closed by a test that asserts observable behavior, not one that only executes the line.

**Non-Goals:**
- Changing `src/`, including the unreachable `IgnoreEmpty` branch of `BaseIsValidAttribute`.
- Adding a coverage threshold or gate to CI.
- Refactoring existing tests.

## Decisions

**Extend the existing test class when one exists, create one only when it does not.** `RequiredIsValidExtTest`, `RequiredIfOtherIsNullIsValidExtTest`, `RequiredIfOtherNotNullIsValidExtTest`, `BetweenEnumIsValidExtTest`, `RangeItemsIsValidExtTest`, `SingletonItemsIsValidExtTest` and `RemoveAtReferenceExtTest` already exist, so the new cases go there. New files are `Helpers/TryParseTest.cs` and `Utilities/ISelfValidationExtTest.cs` (folders mirror the namespaces of `src/`), plus `ValidationNotificationTest/` files for the notification gaps, following `AddNotFoundTest` and `AddWithISelfValidationTest`.

**Test the attribute guards through the attribute constructors.** The guards in `BetweenEnumIsValidAttribute` and `RangeItemsIsValidAttribute` throw `ArgumentException`, so the tests instantiate the attribute directly and assert the exception type and `ParamName`. Going through the `*IsValidExt` methods would also work, but could stop at an earlier guard and leave the attribute guard uncovered.

**Use `Assert.Throws<ArgumentNullException>` for `SetLastMessage`.** Both guards throw `ArgumentNullException`, including the blank `displayName`, so the cases are a `Theory` over `null`, `""` and `"  "`.

**Cover the "error already exists" branch with a prior error on the same reference.** For the three `Required*` extensions, the test adds an error for the reference first (through `AddError` or a previous failing validation) and then calls the validator. It asserts that no second message is added. Variants use a null reference and a reference that differs only in casing, which are the operands the partial branches report.

**Do not use `[ExcludeFromCodeCoverage]` or exclusion filters.** They would hide the `IgnoreEmpty` branch instead of documenting it. The remaining gap is recorded in the proposal and can be handled by a later change that simplifies `src/`.

## Risks / Trade-offs

- [A test passes without asserting the behavior the line implements] → Each task states the observable result to assert, not only that the line runs.
- [Cobertura reports every class twice, which makes totals look worse or doubles the list] → Compare by file and line number, not by row count.
- [New tests couple to current error message text] → Assert on `Type`, `Reference` and message count, and compare text only through `Resource` values the existing tests already use.
- [Coverage numbers differ by SDK] → Measure with the local SDK, and expect the same result on CI's 7.0.x because the project targets `net7.0`.
