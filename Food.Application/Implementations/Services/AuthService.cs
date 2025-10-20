using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

using Food.Application.Authorization;
using Food.Application.Dtos;
using Food.Application.Interfaces.Services;
using Food.Domain.Entities;
using Food.Domain.Enums;

using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Food.Application.Implementations.Services;
public class AuthService : IAuthService
{
	private readonly UserManager<ApplicationUser> _userManager;
	private readonly RoleManager<IdentityRole> _roleManager;
	private readonly IConfiguration _config;

	public AuthService(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, IConfiguration config)
	{
		_userManager = userManager;
		_config = config;
		_roleManager = roleManager;
	}

	public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
	{
		var existing = await _userManager.FindByEmailAsync(request.Email);
		if(existing != null)
			throw new InvalidOperationException("Email already in use.");

		var user = new ApplicationUser
		{
			UserName = request.Email,
			Email = request.Email,
			Name = request.Name,
			RegistrationDate = DateTime.UtcNow,
			Role = UserRole.Client,
			EmailConfirmed = true
		};

		var result = await _userManager.CreateAsync(user, request.Password);
		if(!result.Succeeded)
		{
			var errors = string.Join("; ", result.Errors.Select(e => e.Description));
			throw new InvalidOperationException(errors);
		}

		return await CreateToken(user);
	}

	public async Task<AuthResponse> LoginAsync(LoginRequest request)
	{
		var user = await _userManager.FindByEmailAsync(request.Email);
		if(user == null || !await _userManager.CheckPasswordAsync(user, request.Password))
			throw new UnauthorizedAccessException("Invalid credentials.");

		return await CreateToken(user);
	}

	private async Task<AuthResponse> CreateToken(ApplicationUser user)
	{
		var role = await _roleManager.FindByNameAsync(user.Role.ToString());
		var permissions = await _roleManager.GetClaimsAsync(role);

		var claims = new List<Claim>
		{
			new(ClaimTypes.NameIdentifier, user.Id),
			new(ClaimTypes.Email, user.Email!),
			new("role", user.Role.ToString())
		};

		claims.AddRange(permissions);

		var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
		var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

		var token = new JwtSecurityToken(
			issuer: _config["Jwt:Issuer"],
			audience: _config["Jwt:Audience"],
			claims: claims,
			expires: DateTime.UtcNow.AddHours(2),
			signingCredentials: creds);

		var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

		return new AuthResponse
		{
			Token = tokenString,
			UserId = user.Id,
			Email = user.Email!,
			Role = user.Role
		};
	}
}