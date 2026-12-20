namespace Cirreum.Identity.Provisioning;

/// <summary>
/// Provides context about the user and calling application during an external
/// identity provider's token issuance callback.
/// Passed to <see cref="IUserProvisioner"/> by provider-specific callback handlers
/// (for example for an OIDC webhook or Entra External ID).
/// </summary>
public sealed class ProvisionContext {

	/// <summary>
	/// Gets the identifier of the identity provider instance that triggered this provisioning call.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Matches the instance key configured under
	/// <c>Cirreum:Identity:Providers:{Oidc|EntraExternalId}:Instances:{key}</c> in
	/// <c>appsettings.json</c>. Each instance registers its <see cref="IUserProvisioner"/> in DI
	/// as a keyed service under this same key, so an application consuming multiple identity
	/// providers can register one provisioner per source and have the correct one resolved
	/// automatically.
	/// </para>
	/// <para>
	/// Most single-IdP applications can ignore this field — it is only meaningful when a host
	/// serves provisioning callbacks from more than one provider at once, or when auditing
	/// which provider a user came through.
	/// </para>
	/// </remarks>
	public required string Source { get; init; }

	/// <summary>
	/// Gets the external identity provider's unique identifier for the user being authenticated.
	/// </summary>
	/// <remarks>
	/// For Entra External ID this is the Entra object ID assigned to the user.
	/// For Descope this is the Descope user ID.
	/// Consuming applications typically store this as <c>ExternalUserId</c> on their own
	/// user record for future lookup.
	/// </remarks>
	public required string ExternalUserId { get; init; }

	/// <summary>
	/// Gets the correlation ID from the identity provider callback payload.
	/// Used for tracing the token issuance request end-to-end. Empty when the payload has none.
	/// </summary>
	public required string CorrelationId { get; init => field = value ?? ""; }

	/// <summary>
	/// Gets the app ID of the client application that initiated the authentication request.
	/// This is the application the user is signing into, not the claims/provisioning endpoint app itself.
	/// Empty when the payload has none.
	/// </summary>
	public required string ClientAppId { get; init => field = value ?? ""; }

	/// <summary>
	/// Gets the email address of the user being authenticated.
	/// </summary>
	/// <remarks>
	/// May be an empty string if the identity provider did not supply an email address
	/// (for example certain social identity providers with email sharing disabled).
	/// Provisioners performing email-based invitation lookup should handle this case.
	/// <see cref="EmailVerified"/> tells whether the identity provider verified the address.
	/// </remarks>
	public required string Email { get; init => field = value ?? ""; }

	/// <summary>
	/// Gets whether the identity provider verified that the user owns <see cref="Email"/>.
	/// </summary>
	/// <value>
	/// <see langword="true"/> or <see langword="false"/> when the identity provider says so;
	/// <see langword="null"/> when it does not say, which is normal for some providers and for
	/// federated sign-ins.
	/// </value>
	public bool? EmailVerified { get; init; }

}
