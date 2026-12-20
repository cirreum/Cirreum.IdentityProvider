# Cirreum.IdentityProvider 3.0.0-preview.1 — provisioning on .NET 11

The first preview of Cirreum.IdentityProvider 3.0.0, the package's move to .NET 11.

## What's in this preview

**Targets `net11.0`.** `net10.0` applications stay on 2.x, which continues to be serviced.

**A provisioner can learn whether the email was verified.** `ProvisionContext.EmailVerified` is `true`, `false`, or
`null` when the identity provider does not say. `InvitationUserProvisionerBase` does not redeem an invitation when it
is `false`. It stays `null`, and nothing changes, until the provider package fills it in.

**A returning user can be refused.** Override `ProvisionReturningUserAsync`, for example for an account that was
disabled. By default a returning user is allowed, as before.

**Two instances with one route are refused at startup.** Before, every sign-in on that route failed.

**On `Cirreum.Providers` 2.0.0-preview.1.** Everything in 2.1.3 is included.

## Compatibility

Breaking: see [MIGRATION-v3.md](MIGRATION-v3.md). The configuration does not change. This is a prerelease; the
3.0.0 surface may still change before GA.

## See also

- [MIGRATION-v3.md](MIGRATION-v3.md)
- [CHANGELOG.md](CHANGELOG.md) — `[Unreleased]` collects every 3.0.0 change across the previews.
