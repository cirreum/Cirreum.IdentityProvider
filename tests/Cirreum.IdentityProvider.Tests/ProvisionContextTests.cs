namespace Cirreum.IdentityProvider.Tests;

public class ProvisionContextTests {

	[Fact]
	public void Fields_the_identity_provider_left_out_are_empty() {
		var context = new ProvisionContext {
			Source = "test",
			ExternalUserId = "ext-1",
			CorrelationId = null!,
			ClientAppId = null!,
			Email = null!,
		};

		context.CorrelationId.Should().BeEmpty();
		context.ClientAppId.Should().BeEmpty();
		context.Email.Should().BeEmpty();
	}

	[Fact]
	public void Supplied_fields_are_kept() {
		var context = new ProvisionContext {
			Source = "test",
			ExternalUserId = "ext-1",
			CorrelationId = "corr",
			ClientAppId = "app",
			Email = "Jane@example.com",
		};

		context.CorrelationId.Should().Be("corr");
		context.ClientAppId.Should().Be("app");
		context.Email.Should().Be("Jane@example.com");
	}

}
