# Cirreum.IdentityProvider Changelog

All notable changes to **Cirreum.IdentityProvider** are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Breaking

- Targets `net11.0` only. `net10.0` applications stay on 2.x. See [MIGRATION-v3.md](MIGRATION-v3.md).
- Two enabled instances with the same route are refused at startup, also when they belong to different
  providers. Every sign-in on such a route failed.

### Added

- `ProvisionContext.EmailVerified`: whether the identity provider verified the email, or `null` when it does
  not say. `InvitationUserProvisionerBase` denies the login of a new user when it is `false`.
- `UserProvisionerBase.ProvisionReturningUserAsync`. Override it to refuse a returning user, or to do more when
  one returns. By default they are allowed, as before.

### Changed

- References `Cirreum.Providers` 2.0.0-preview.1.

## [2.1.3] - 2026-12-20

### Fixed

- `ProvisionContext.Email`, `CorrelationId` and `ClientAppId` are empty when the identity provider does not
  supply them, as documented. They could be `null`, and a provisioner that relied on the documentation failed
  the sign-in.
- The documentation:
  - the sample user type failed the sign-in of a user without roles;
  - the sample that registers provisioners did not compile;
  - it promised a startup check for instances without a provisioner, which does not exist;
  - it now says that an invitation is only as safe as the identity provider's check of the email.

## [2.1.2] - 2026-12-14

### Updated

- Updated NuGet packages (.NET 10.0.16 security servicing wave).

## [2.1.1] - 2026-11-29

### Updated

- Updated NuGet packages (.NET 10.0.15 servicing wave).

## [2.1.0] - 2026-10-25

### Changed

- **The provisioning duration histogram records seconds, under a new name:**
  `cirreum.identity.provision.duration` (`ms`) is now `cirreum.identity.provisioning.duration`
  (`s`). Update dashboards and alerts — a 250 ms threshold is now `0.25`. This follows the
  OpenTelemetry semantic conventions and the .NET built-in request-duration histograms, as every
  Cirreum duration histogram now does. The name changed with the unit so a query on the old name
  returns nothing rather than values 1000× off. The histogram carries seconds-sized bucket
  boundaries (`0.005` … `10`); the OpenTelemetry SDK's defaults are sized for milliseconds.
  `cirreum.identity.provision.count` and `cirreum.identity.provision.claims` are unchanged.

### Updated

- Updated NuGet packages.

## [2.0.2] - 2026-08-16

### Updated

- Updated NuGet packages.

## [2.0.1] - 2026-07-29

### Fixed

- `ProvisioningTrace` now states `ActivityKind.Internal` explicitly on the `identity.provision`
  activity instead of taking the silent default. `Internal` was already the effective — and
  correct — kind: the span wraps the admit/deny and claim-mint decision *inside* the ASP.NET
  request that received the callback, so it is not the span where work arrives. No behavior
  change; the kind is now a recorded decision rather than an omission, per the convention that
  tracks pass the kind explicitly even when it is `Internal`.

### Updated

- Updated NuGet packages.

## [2.0.0] - 2026-07-23

Provisioning widens beyond roles: an application now supplies an arbitrary set of identity
claims to mint into the issued token, with roles folded in as one claim among them. Every
provisioned claim lives in a `custom*` wire namespace that cannot collide with a native
identity-provider claim. This is a breaking reshape of the provisioning contract — see
`MIGRATION-v2.md` (ADR-0033).

### Added

- `IdentityClaim` — one constituent of a provisioned identity (a `custom*` wire name plus
  one-or-more values), built via the factories `IdentityClaim.Roles(...)`,
  `IdentityClaim.Name(...)`, and `IdentityClaim.Of(name, ...)`. The constructor is private, so
  every claim is guaranteed to carry a `custom*` wire name; `Of` prefixes idempotently, and a
  reserved wire-protocol name (`correlationId`) throws at construction.
- `CustomClaimNames` — the `custom*` wire prefix, the reserved `customRoles` / `customName`
  wire names, and the reserved-protocol-name set.
- `IProvisionedIdentity` — the lightweight identity an application provisions (`ExternalUserId`
  + `Claims`), distinct from `IApplicationUser` (the full db-backed user). Replaces
  `IProvisionedUser`.
- `IdentityClaimExtensions.ToClaimMap` — projects an `IdentityClaim` set to a canonical
  name→values map, merging (union, distinct) any repeated claim type. Shared by the provider
  adapters.
- `ProvisioningTelemetry` / `ProvisioningTrace` — an OpenTelemetry surface for the
  provisioning callback (one `ActivitySource` + `Meter` named `Cirreum.Identity.Provisioning`):
  a span per callback plus duration, outcome-count, and minted-claim-count metrics. No user
  identifiers or email are tagged.

### Changed

- `ProvisionResult.Allowed` now carries `IReadOnlyList<IdentityClaim> Claims`, and the single
  factory is `ProvisionResult.Allow(IReadOnlyList<IdentityClaim>)`. `Allow([])` is a valid
  admit-with-no-claims outcome — an empty result is no longer treated as a provisioner error.
- `UserProvisionerBase`, `SelfServiceUserProvisionerBase`, and `InvitationUserProvisionerBase`
  read `IProvisionedIdentity.Claims`.

### Removed

- `IProvisionedUser` (renamed to `IProvisionedIdentity`) and its `Roles` member.
- `ProvisionResult.Allow(params string[])` and `ProvisionResult.Allow(IReadOnlyList<string>)`,
  and the `Allowed(IReadOnlyList<string> Roles)` shape.

### Migration

- The provisioning contract no longer models roles as a first-class list; implement
  `IProvisionedIdentity` (was `IProvisionedUser`) and project roles (and any other claims)
  through `Claims` via `IdentityClaim.Roles(...)`. Whether a user must carry roles is expressed
  by the shape of your own provisioned-identity type, not enforced by the framework. Step-by-step
  in `MIGRATION-v2.md`.

## [1.0.8] - 2026-07-20

### Fixed

- The registrar's duplicate-instance-key guard was process-global static state: a
  second host composed in the same process (the integration-test norm) re-registering
  the same instance key threw "already been registered" even though its own
  composition was clean. Guard state now lives in the service collection, so hosts
  are fully isolated (ADR-0028 principle; rider on the ADR-0030/0031 wave).

## [1.0.7] - 2026-07-18

### Updated

- Updated NuGet packages.

## [1.0.6] - 2026-07-04

### Updated

- Updated NuGet packages.

## [1.0.5] - 2026-06-05

### Fixed

- Updated dependencies to their latest versions to pick up upstream fixes:
  - `Cirreum.Providers` `1.1.1` → `1.2.1`

## [1.0.4]

Baseline release. Prior history predates this changelog.
