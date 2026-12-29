# validation-notification Specification

## Purpose

Defines how ValidationNotification, HasNotificationExt and AddNotificationExt handle the Unauthenticated, Forbidden and Empty validation types.

## Requirements

### Requirement: Add methods for the new types
`ValidationNotification` SHALL provide `AddUnauthenticated`, `AddForbidden` and `AddEmpty`, each with an overload taking a message and overloads taking an expression (`Expression<Func<T, object>>` and `Expression<Func<T, P>>`), adding a message of `ValidationType.Unauthenticated`, `Forbidden` and `Empty` respectively. `AddUnauthenticated` and `AddForbidden` SHALL accept an optional exception; `AddEmpty` SHALL NOT.

#### Scenario: Add by message
- **WHEN** `AddForbidden("No access", "Field")` is called
- **THEN** `Messages` contains one message with `Type == Forbidden`, `Reference == "Field"` and `Code == ValidationCode.Forbidden`

#### Scenario: Add by expression
- **WHEN** `AddUnauthenticated<Model>(x => x.Name)` is called without a message
- **THEN** the message uses the default not-valid text and the reference is the property path

#### Scenario: Empty is not an error
- **WHEN** `AddEmpty("No data")` is called
- **THEN** the notification remains valid

### Requirement: Has notification queries for the new types
`HasNotificationExt` SHALL provide `HasUnauthenticatedNotification`, `HasForbiddenNotification` and `HasEmptyNotification` for `ISelfValidation` sources and for `ValidationNotification` sources, returning true only when a message of that type exists for the expression's reference.

#### Scenario: Matching type and reference
- **WHEN** a Forbidden message exists for `x => x.Name`
- **THEN** `HasForbiddenNotification(x => x.Name)` returns true and `HasUnauthenticatedNotification(x => x.Name)` returns false

#### Scenario: Different reference
- **WHEN** an Empty message exists for `x => x.Name`
- **THEN** `HasEmptyNotification(x => x.Email)` returns false

### Requirement: Add notification extensions for the new types
`AddNotificationExt` SHALL provide `AddUnauthenticatedNotification`, `AddForbiddenNotification` and `AddEmptyNotification` for `ISelfValidation` sources, delegating to the corresponding `ValidationNotification.Add*` method of `Notifications`.

#### Scenario: Add through the source object
- **WHEN** `AddForbiddenNotification(x => x.Name, "No access")` is called on an `ISelfValidation` object
- **THEN** its `Notifications` contains one `Forbidden` message with `Code == ValidationCode.Forbidden`
