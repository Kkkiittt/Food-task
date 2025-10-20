using Food.Domain.Enums;

namespace Food.Application.Authorization;

public static class RolePermissions
{
	public static string[] GetPermissionsForRole(UserRole role) => role switch
	{
		UserRole.Admin => new[]
		{
			PermissionConstants.Restaurants.View,
			PermissionConstants.Restaurants.Manage,
			PermissionConstants.Menu.View,
			PermissionConstants.Menu.Manage,
			PermissionConstants.Orders.View,
			PermissionConstants.Orders.Create,
			PermissionConstants.Orders.Manage,
			PermissionConstants.Couriers.View,
			PermissionConstants.Couriers.Manage
		},
		UserRole.Courier => new[]
		{
			PermissionConstants.Orders.View,
			PermissionConstants.Orders.Manage,
			PermissionConstants.Couriers.View
		},
		UserRole.Client => new[]
		{
			PermissionConstants.Restaurants.View,
			PermissionConstants.Menu.View,
			PermissionConstants.Orders.Create,
			PermissionConstants.Orders.View
		},
		_ => Array.Empty<string>()
	};
}