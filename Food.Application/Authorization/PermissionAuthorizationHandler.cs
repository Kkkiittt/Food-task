
using Microsoft.AspNetCore.Authorization;

namespace Food.Application.Authorization;

public class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
{
	protected override Task HandleRequirementAsync(
		AuthorizationHandlerContext context,
		PermissionRequirement requirement)
	{
		// Check if user has a claim of type "Permission" with value == required permission
		if(context.User.HasClaim("Permission", requirement.Permission))
		{
			context.Succeed(requirement);
		}

		return Task.CompletedTask;
	}
}