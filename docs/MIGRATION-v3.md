# Cirreum.IdentityProvider v2 → v3 Migration

## Why v3

v3 is the package's move to .NET 11. A provisioner can now learn whether an email was verified, and refuse a
returning user.

## Breaking Changes — Find/Replace Table

| Removed or changed | Replace with |
|---|---|
| `net10.0` | `net11.0`. A `net10.0` application stays on 2.x. |
| Two enabled instances with the same `Route` | A route for each. The application does not start otherwise. |

## New Capabilities

| Capability | Use |
|---|---|
| `ProvisionContext.EmailVerified` | `true`, `false`, or `null` when the identity provider does not say. |
| `ProvisionReturningUserAsync` | Override it to refuse a returning user, or to do more when one returns. |

## Migration Walkthrough

1. **Target `net11.0`** and use the .NET 11 SDK.
2. **Start the application.** The error names two instances that share a route.
3. **If you use invitations,** decide about `EmailVerified`. `InvitationUserProvisionerBase` refuses `false`.
   `null` is allowed, as before, because many providers do not say. To refuse `null` too, override
   `ProvisionAsync` or check it in your own `ProvisionNewUserAsync`.
4. **If you replaced `ProvisionAsync`** only to act on a returning user, you can override
   `ProvisionReturningUserAsync` instead. Your override keeps working if you leave it.
5. **If users can be disabled,** override `ProvisionReturningUserAsync` and return `ProvisionResult.Deny()` for them.
   Let `FindUserAsync` return disabled users: one it leaves out is onboarded as a new user.

## What Didn't Change

- The configuration: the same sections, keys and defaults.
- `IUserProvisioner`, `ProvisionResult`, `IdentityClaim` and the `custom*` claim names.
- The telemetry names.

## Downstream Package Impact

The identity provider packages and the runtime packages that compose them need a version that targets `net11.0`.
`EmailVerified` stays `null` until the provider package fills it in.

## See also

- [CHANGELOG.md](CHANGELOG.md)
