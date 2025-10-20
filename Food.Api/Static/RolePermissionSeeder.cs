using System.Security.Claims;

using Food.Application.Authorization;
using Food.Domain.Enums;

using Microsoft.AspNetCore.Identity;

namespace Food.Api.Static;

public class IdentityRolePermissionSeeder
{
	public static async Task SeedAsync(RoleManager<IdentityRole> roleManager)
	{
		await CreateRoleIfNotExists(roleManager, UserRole.Admin.ToString(), new[]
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
		});

		await CreateRoleIfNotExists(roleManager, UserRole.Courier.ToString(), new[]
		{
			PermissionConstants.Orders.View,
			PermissionConstants.Orders.Manage,
			PermissionConstants.Couriers.View
		});

		await CreateRoleIfNotExists(roleManager, UserRole.Client.ToString(), new[]
		{
			PermissionConstants.Restaurants.View,
			PermissionConstants.Menu.View,
			PermissionConstants.Orders.Create,
			PermissionConstants.Orders.View
		});
	}

	private static async Task CreateRoleIfNotExists(RoleManager<IdentityRole> roleManager, string roleName, string[] permissions)
	{
		if(!await roleManager.RoleExistsAsync(roleName))
		{
			await roleManager.CreateAsync(new IdentityRole(roleName));
		}

		var role = await roleManager.FindByNameAsync(roleName);
		var existingClaims = (await roleManager.GetClaimsAsync(role))
			.ToDictionary(c => c.Value, c => c.Type);

		foreach(var permission in permissions)
		{
			if(!existingClaims.ContainsKey(permission))
			{
				await roleManager.AddClaimAsync(role, new Claim("Permission", permission));
			}
		}
	}
}