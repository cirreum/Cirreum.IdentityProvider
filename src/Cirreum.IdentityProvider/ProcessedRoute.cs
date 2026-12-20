namespace Cirreum.Identity;

/// <summary>
/// Records the callback route of a registered instance in the service collection, so that a second
/// instance with the same route can be refused.
/// </summary>
/// <param name="Route">The route, in the form that routing compares.</param>
/// <param name="ProviderName">The provider that uses the route.</param>
/// <param name="InstanceKey">The instance that uses the route.</param>
internal sealed record ProcessedRoute(string Route, string ProviderName, string InstanceKey) {

	// Routing ignores case, and a slash at either end.
	internal static ProcessedRoute Create(string route, string providerName, string instanceKey) =>
		new(route.Trim().Trim('/').ToLowerInvariant(), providerName, instanceKey);

}
