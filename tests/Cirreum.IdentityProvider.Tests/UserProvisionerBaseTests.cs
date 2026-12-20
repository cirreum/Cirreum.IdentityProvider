namespace Cirreum.IdentityProvider.Tests;

public class UserProvisionerBaseTests {

	private sealed record TestIdentity(string ExternalUserId, IReadOnlyList<IdentityClaim> Claims) : IProvisionedIdentity;

	private sealed class TestProvisioner(TestIdentity? existing, TestIdentity? onboarded)
		: UserProvisionerBase<TestIdentity> {

		public bool OnboardCalled { get; private set; }

		protected override Task<TestIdentity?> FindUserAsync(string externalUserId, CancellationToken cancellationToken) =>
			Task.FromResult(existing);

		protected override Task<ProvisionResult> ProvisionNewUserAsync(ProvisionContext context, CancellationToken cancellationToken) {
			this.OnboardCalled = true;
			return Task.FromResult(onboarded is not null
				? ProvisionResult.Allow(onboarded.Claims)
				: ProvisionResult.Deny());
		}
	}

	private sealed class DisablingProvisioner(TestIdentity existing, string disabledId) : UserProvisionerBase<TestIdentity> {

		public bool OnboardCalled { get; private set; }

		public ProvisionContext? SeenContext { get; private set; }

		protected override Task<TestIdentity?> FindUserAsync(string externalUserId, CancellationToken cancellationToken) =>
			Task.FromResult<TestIdentity?>(existing);

		protected override Task<ProvisionResult> ProvisionReturningUserAsync(
			TestIdentity user, ProvisionContext context, CancellationToken cancellationToken) {
			this.SeenContext = context;
			return user.ExternalUserId == disabledId
				? Task.FromResult(ProvisionResult.Deny())
				: base.ProvisionReturningUserAsync(user, context, cancellationToken);
		}

		protected override Task<ProvisionResult> ProvisionNewUserAsync(ProvisionContext context, CancellationToken cancellationToken) {
			this.OnboardCalled = true;
			return Task.FromResult(ProvisionResult.Deny());
		}
	}

	[Fact]
	public async Task Application_can_refuse_a_returning_user_without_onboarding_them_again() {
		var provisioner = new DisablingProvisioner(new TestIdentity("ext-1", []), disabledId: "ext-1");
		var context = Context();

		var result = await provisioner.ProvisionAsync(context);

		result.Should().BeOfType<ProvisionResult.Denied>();
		provisioner.OnboardCalled.Should().BeFalse();
		provisioner.SeenContext.Should().BeSameAs(context);
	}

	[Fact]
	public async Task Application_can_fall_back_to_the_default_for_a_returning_user() {
		var claims = new[] { IdentityClaim.Roles("admin") };
		var provisioner = new DisablingProvisioner(new TestIdentity("ext-1", claims), disabledId: "someone-else");

		var result = await provisioner.ProvisionAsync(Context());

		result.Should().BeOfType<ProvisionResult.Allowed>().Which.Claims.Should().BeSameAs(claims);
	}

	private static ProvisionContext Context() => new() {
		Source = "test",
		ExternalUserId = "ext-1",
		CorrelationId = "corr",
		ClientAppId = "app",
		Email = "",
	};

	[Fact]
	public async Task Returning_identity_is_allowed_with_its_claims() {
		var claims = new[] { IdentityClaim.Roles("admin") };
		var provisioner = new TestProvisioner(new TestIdentity("ext-1", claims), onboarded: null);

		var result = await provisioner.ProvisionAsync(Context());

		result.Should().BeOfType<ProvisionResult.Allowed>().Which.Claims.Should().BeSameAs(claims);
		provisioner.OnboardCalled.Should().BeFalse();
	}

	[Fact]
	public async Task Unknown_identity_delegates_to_onboarding() {
		var provisioner = new TestProvisioner(
			existing: null,
			onboarded: new TestIdentity("ext-1", [IdentityClaim.Roles("user")]));

		var result = await provisioner.ProvisionAsync(Context());

		provisioner.OnboardCalled.Should().BeTrue();
		result.Should().BeOfType<ProvisionResult.Allowed>();
	}

}
