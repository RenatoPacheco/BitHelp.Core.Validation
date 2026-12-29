# validation-type Specification

## Purpose

Defines the stable numeric values, error classification and ValidationCode mapping of ValidationType and ValidationMessage.

## Requirements

### Requirement: Stable numeric values of ValidationType
`ValidationType` SHALL keep the numeric values of the 1.0.0 members (`Fatal`=0, `Error`=1, `Unauthorized`=2, `NotFound`=3, `Alert`=4, `Success`=5, `Info`=6) and SHALL define the newer members after them (`Unauthenticated`=7, `Forbidden`=8, `Empty`=9).

#### Scenario: Existing values are unchanged
- **WHEN** `ValidationType.NotFound`, `Alert`, `Success` and `Info` are cast to `int`
- **THEN** the results are 3, 4, 5 and 6

#### Scenario: New values come after Info
- **WHEN** `Unauthenticated`, `Forbidden` and `Empty` are cast to `int`
- **THEN** the results are 7, 8 and 9

### Requirement: Error classification of ValidationType
`ValidationMessage.IsTypeError` SHALL return true for `Fatal`, `Error`, `Unauthorized`, `Unauthenticated`, `Forbidden` and `NotFound`, and false for `Alert`, `Success`, `Info` and `Empty`, independently of the numeric order of the enum.

#### Scenario: Error types
- **WHEN** `IsTypeError` is evaluated for `Unauthenticated` or `Forbidden`
- **THEN** it returns true

#### Scenario: Informative types
- **WHEN** `IsTypeError` is evaluated for `Empty`
- **THEN** it returns false

#### Scenario: Notification validity
- **WHEN** a `ValidationNotification` contains only an `Empty` message
- **THEN** `IsValid()` returns true

### Requirement: ValidationCode follows ValidationType
`ValidationMessage.Code` SHALL map `Fatal` to `InternalServerError`, `Error` to `BadRequest`, `Unauthorized` and `Unauthenticated` to `Unauthorized`, `Forbidden` to `Forbidden`, `NotFound` to `NotFound`, `Alert` to `Accepted`, `Success` and `Info` to `OK`, and `Empty` to `NoContent`. When no code was set explicitly, `Code` SHALL reflect the current `Type`, including after `Type` is reassigned and for messages created through the protected constructor.

#### Scenario: Code after Type change
- **WHEN** a message created with `ValidationType.Error` has its `Type` set to `ValidationType.Forbidden`
- **THEN** `Code` is `ValidationCode.Forbidden`

#### Scenario: Explicit code is preserved
- **WHEN** `Code` is explicitly set to `ValidationCode.Conflict` and `Type` is later changed
- **THEN** `Code` remains `ValidationCode.Conflict`

