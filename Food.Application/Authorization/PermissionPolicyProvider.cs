using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace Food.Application.Authorization;

public class PermissionPolicyProvider : IAuthorizationPolicyProvider
{
	private const string PERMISSION_PREFIX = "Permissions.";
	private readonly DefaultAuthorizationPolicyProvider _fallbackProvider;

	public PermissionPolicyProvider(IOptions<AuthorizationOptions> options)
	{
		_fallbackProvider = new DefaultAuthorizationPolicyProvider(options);
	}

	public Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
	{
		// If policy name starts with "Permissions.", treat it as a permission check
		if(policyName.StartsWith(PERMISSION_PREFIX, StringComparison.OrdinalIgnoreCase))
		{
			var policy = new AuthorizationPolicyBuilder()
				.AddRequirements(new PermissionRequirement(policyName))
				.Build();
			return Task.FromResult<AuthorizationPolicy?>(policy);
		}

		// Otherwise, fall back to default behavior (e.g., role-based policies)
		return _fallbackProvider.GetPolicyAsync(policyName);
	}

	public Task<AuthorizationPolicy> GetDefaultPolicyAsync() =>
		_fallbackProvider.GetDefaultPolicyAsync();

	public Task<AuthorizationPolicy?> GetFallbackPolicyAsync() =>
		_fallbackProvider.GetFallbackPolicyAsync();
}