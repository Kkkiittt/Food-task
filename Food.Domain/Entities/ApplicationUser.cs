using Food.Domain.Enums;

namespace Food.Domain.Entities;

using Microsoft.AspNetCore.Identity;

public class ApplicationUser : IdentityUser
{
	public string Name { get; set; } = string.Empty;
	public string? Phone { get; set; }
	public string? Address { get; set; }
	public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;
	public UserRole Role { get; set; } = UserRole.Client;
}