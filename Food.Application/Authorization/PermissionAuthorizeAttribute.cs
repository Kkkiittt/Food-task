using Microsoft.AspNetCore.Authorization;

namespace Food.Application.Authorization;

public class PermissionAuthorizeAttribute : AuthorizeAttribute
{
	public PermissionAuthorizeAttribute(string permission)
	{
		Policy = permission; // Use permission string as policy name
	}
}