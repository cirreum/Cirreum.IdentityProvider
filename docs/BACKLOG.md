# Backlog

Deferred work for **Cirreum.IdentityProvider**. Items here are tracked but not yet ready
to ship — either because the cost outweighs the benefit in isolation, or
because they're waiting on a forcing function (a related change, a consumer
upgrade, a coordinated multi-repo rollout).

## How this file works

- Each item is a `###` heading so it can be linked to and parsed.
- Each item declares **`SemVer:`** (`Patch` | `Minor` | `Major` | `Unspecified`),
  **`Trigger:`** (the human-readable condition that will make it ready), and
  **`Noted:`** (the date the item was added).
- The Cirreum DevOps release scripts (`PatchRelease`, `MinorRelease`,
  `MajorRelease`) surface items at-or-below the requested bump level so the
  operator can decide whether to fold them in before tagging.
- Items that ship: move from this file to `docs/CHANGELOG.md` under
  `[Unreleased]`. Items that grow into design discussions: promote to an ADR.

## Queued

### Say whether the email is verified

- **SemVer:** Major
- **Trigger:** the .NET 11 branch (3.0). Decided on 2026-12-20.
- **Noted:** 2026-12-20

Add an optional `bool? EmailVerified` to `ProvisionContext`. `true`: the identity provider verified the address.
`null`: it did not say, which is normal for some providers and for federation. `false`: it says that it did not.
`InvitationUserProvisionerBase` refuses only `false`, so nothing changes for providers that do not say.

### Let a provisioner act on a returning user

- **SemVer:** Major
- **Trigger:** the .NET 11 branch (3.0). Proposed.
- **Noted:** 2026-12-20

`UserProvisionerBase` always allows a returning user. Add an overridable `ProvisionReturningUserAsync`, so that an
application can refuse a disabled user, or do more at that point, without replacing `ProvisionAsync`.

### Refuse two instances with the same route

- **SemVer:** Major
- **Trigger:** the .NET 11 branch (3.0). Proposed.
- **Noted:** 2026-12-20

The application starts, and every sign-in on that route fails with an `AmbiguousMatchException`. Refuse it at startup,
also when the two instances belong to different providers.
