namespace Cirreum.IdentityProvider.Tests;

public class OnboardingProvisionerTests {

	private sealed record TestIdentity(string ExternalUserId) : IProvisionedIdentity {
		public IReadOnlyList<IdentityClaim> Claims => [IdentityClaim.Roles("invited")];
	}

	private sealed class InvitationProvisioner(string? invitedEmail) : InvitationUserProvisionerBase<TestIdentity> {

		public int RedeemCalls { get; private set; }

		protected override Task<TestIdentity?> FindUserAsync(string externalUserId, CancellationToken cancellationToken) =>
			Task.FromResult<TestIdentity?>(null);

		protected override Task<TestIdentity?> RedeemInvitationAsync(string email, string externalUserId, CancellationToken cancellationToken) {
			this.RedeemCalls++;
			return Task.FromResult(email == invitedEmail ? new TestIdentity(externalUserId) : null);
		}

	}

	private sealed class SelfServiceProvisioner(bool accept) : SelfServiceUserProvisionerBase<TestIdentity> {

		protected override Task<TestIdentity?> FindUserAsync(string externalUserId, CancellationToken cancellationToken) =>
			Task.FromResult<TestIdentity?>(null);

		protected override Task<TestIdentity?> CreateSelfServiceUserAsync(ProvisionContext context, CancellationToken cancellationToken) =>
			Task.FromResult(accept ? new TestIdentity(context.ExternalUserId) : null);

	}

	private static ProvisionContext Context(string? email, bool? emailVerified = null) => new() {
		Source = "test",
		ExternalUserId = "ext-1",
		CorrelationId = "corr",
		ClientAppId = "app",
		Email = email!,
		EmailVerified = emailVerified,
	};

	[Fact]
	public async Task Invited_email_is_allowed_with_the_claims_of_the_new_user() {
		var result = await new InvitationProvisioner("jane@example.com").ProvisionAsync(Context("jane@example.com"));

		result.Should().BeOfType<ProvisionResult.Allowed>()
			.Which.Claims.Should().ContainSingle().Which.Values.Should().Equal("invited");
	}

	[Fact]
	public async Task Email_without_an_invitation_is_denied() {
		var result = await new InvitationProvisioner("jane@example.com").ProvisionAsync(Context("other@example.com"));

		result.Should().BeOfType<ProvisionResult.Denied>();
	}

	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData("   ")]
	public async Task Missing_email_is_denied_without_looking_for_an_invitation(string? email) {
		var provisioner = new InvitationProvisioner(email);

		var result = await provisioner.ProvisionAsync(Context(email));

		result.Should().BeOfType<ProvisionResult.Denied>();
		provisioner.RedeemCalls.Should().Be(0);
	}

	[Theory]
	[InlineData(true)]
	[InlineData(null)]
	public async Task Verified_or_unknown_email_redeems_the_invitation(bool? emailVerified) {
		var provisioner = new InvitationProvisioner("jane@example.com");

		var result = await provisioner.ProvisionAsync(Context("jane@example.com", emailVerified));

		result.Should().BeOfType<ProvisionResult.Allowed>();
	}

	[Fact]
	public async Task Unverified_email_never_reaches_the_invitation() {
		var provisioner = new InvitationProvisioner("jane@example.com");

		var result = await provisioner.ProvisionAsync(Context("jane@example.com", emailVerified: false));

		result.Should().BeOfType<ProvisionResult.Denied>();
		provisioner.RedeemCalls.Should().Be(0);
	}

	[Fact]
	public async Task Self_service_leaves_an_unverified_email_to_the_application() {
		var result = await new SelfServiceProvisioner(accept: true)
			.ProvisionAsync(Context("jane@example.com", emailVerified: false));

		result.Should().BeOfType<ProvisionResult.Allowed>();
	}

	[Theory]
	[InlineData(true, typeof(ProvisionResult.Allowed))]
	[InlineData(false, typeof(ProvisionResult.Denied))]
	public async Task Self_service_is_allowed_only_when_a_user_is_created(bool accept, Type expected) {
		var result = await new SelfServiceProvisioner(accept).ProvisionAsync(Context(""));

		result.Should().BeOfType(expected);
	}

}
