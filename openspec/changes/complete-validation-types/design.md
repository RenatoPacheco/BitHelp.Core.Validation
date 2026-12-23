## Context

1.0.0 is published and tagged. Its `ValidationType` order was `Fatal, Error, Unauthorized, NotFound, Alert, Success, Info` (0-6). The branch `fix-error` inserted `Unauthenticated` and `Forbidden` after `Unauthorized`, shifting four existing values, and appended `Empty`. `IsTypeError` returns `(int)type <= (int)ValidationType.NotFound`, and `ValidationNotification.IsValid`/`HasError`-style checks rely on it. `ValidationMessage.Code` is a public settable property assigned only in two constructors; the protected parameterless constructor (used by deserializers and subclasses) does not set it.

## Goals / Non-Goals

**Goals:**
- Preserve the 1.0.0 numeric values; additions only.
- Make error classification independent of enum order.
- Keep `Code` consistent with `Type`.
- Provide `Add*`/`Has*Notification` for every type.

**Non-Goals:**
- Changing the `ValidationType` -> `ValidationCode` mapping decided in the branch (`Unauthenticated` and `Unauthorized` both map to 401).
- Adding new localized resources.
- Changing existing `Add*`/`Has*` behavior.

## Decisions

1. **Append new members after `Info` with no explicit numbers shift.** Resulting values: `Unauthenticated`=7, `Forbidden`=8, `Empty`=9. Optionally assign explicit numbers to every member so future edits cannot reorder them silently. Alternative (keep the current order) was rejected because it is a data-breaking change.
2. **`IsTypeError` uses an explicit `switch`** returning true for `Fatal`, `Error`, `Unauthorized`, `Unauthenticated`, `Forbidden`, `NotFound`, false otherwise. Alternative (range comparison with the new order) was rejected because the errors are no longer contiguous.
3. **`Code` derived from `Type`.** Store an optional explicit code; the `Code` getter returns the explicit value when it was set, otherwise `ToCode(Type)`. The `Type` setter does not overwrite an explicitly set code. This keeps `Code` correct after `Type` changes and for deserialized messages, with C# 7.3-compatible syntax. Alternative (recompute in the `Type` setter) was rejected because it would overwrite a caller-chosen code, and would not cover the protected constructor. `ToCode` becomes `static` and is reused.
4. **New `Add*` methods copy the `AddUnauthorized` shape** (string, `Expression<Func<T, object>>`, `Expression<Func<T, P>>`; `message`, `reference`, `exception` parameters) for `Unauthenticated` and `Forbidden`, and the `AddInfo` shape (no exception) for `Empty`, since `Empty` is informative.
5. **`Has*Notification` copy the existing pattern** in `HasNotificationExt`, filtering on `Type` and `Reference`.
6. **Version 1.1.0**: all changes versus 1.0.0 are additive.

## Risks / Trade-offs

- Exhaustive `switch` in consumers sees new enum members -> documented in release notes.
- A getter with fallback means `Code` can no longer be serialized as `None` for old data; it is derived instead. Equality/`Clone` code must be checked so they copy the explicit code, not the derived one.
- `Unauthenticated` and `Unauthorized` sharing 401 is ambiguous for consumers who want to tell them apart; they must use `Type`.

## SonarCloud analysis (added scope)

The 1.1.0 release must be analyzed by SonarCloud before it is finalized, so the `analyze` job in `.github/workflows/integration-tests.yml` must run reliably. Only essential fixes are in scope: installing the .NET 7 SDK in the job, running the tests against the Release build (`--no-build`), and reading the token from the environment. Sonar exclusions, action upgrades and fork-PR conditions are out of scope.
