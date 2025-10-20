using System.Text;

using Food.Api.Static;
using Food.Application.Authorization;
using Food.Application.Implementations.Services;
using Food.Application.Interfaces.Data;
using Food.Application.Interfaces.Services;
using Food.Domain.Entities;
using Food.Domain.Enums;
using Food.Infrastructure.Data;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Connection string
var connectionString = builder.Configuration.GetConnectionString("SqlServer")
	?? "Server=(localdb)\\mssqllocaldb;Database=FoodDeliveryApp;Trusted_Connection=true;";

// DbContext
builder.Services.AddDbContext<IAppDbContext, AppDbContext>(opt =>
	opt.UseSqlServer(connectionString));

// Identity (for user management only � no cookies)
builder.Services.AddIdentityCore<ApplicationUser>(options =>
{
	options.SignIn.RequireConfirmedAccount = false;
	options.User.RequireUniqueEmail = true;
	options.Password.RequireDigit = false;
	options.Password.RequireNonAlphanumeric = false;
	options.Password.RequireUppercase = false;
	options.Password.RequiredLength = 4;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<AppDbContext>();

// Add custom authorization
builder.Services.AddSingleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>();
builder.Services.AddScoped<IAuthorizationHandler, PermissionAuthorizationHandler>();

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ICourierService, CourierService>(); 
builder.Services.AddScoped<IMenuService, MenuService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IRestaurantService, RestaurantService>();

// JWT Settings (use strong secret in real apps)
var jwtKey = builder.Configuration["Jwt:Key"] ?? "super-secret-key-for-throwaway-app-1234567890";
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "FoodDeliveryApp";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "FoodDeliveryApp";

builder.Services.AddAuthentication(options =>
{
	options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
	options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
	options.TokenValidationParameters = new TokenValidationParameters
	{
		ValidateIssuer = true,
		ValidateAudience = true,
		ValidateLifetime = true,
		ValidateIssuerSigningKey = true,
		ValidIssuer = jwtIssuer,
		ValidAudience = jwtAudience,
		IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
	};
});

builder.Services.AddAuthorization();

// OpenAPI
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
	// Define the JWT Bearer scheme
	c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
	{
		Name = "Authorization",
		Type = SecuritySchemeType.Http,
		Scheme = "Bearer",
		BearerFormat = "JWT",
		In = ParameterLocation.Header,
		Description = "Enter JWT token: **Bearer your-token-here**"
	});

	// Apply security requirement globally (optional)
	c.AddSecurityRequirement(new OpenApiSecurityRequirement
	{
		{
			new OpenApiSecurityScheme
			{
				Reference = new OpenApiReference
				{
					Type = ReferenceType.SecurityScheme,
					Id = "Bearer"
				}
			},
			Array.Empty<string>()
		}
	});
});


var app = builder.Build();

// OpenAPI UI
if(app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI();
}

// Ensure DB created
using(var scope = app.Services.CreateScope())
{
	var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
	db.Database.EnsureCreated();
	var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
	var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

	await IdentityRolePermissionSeeder.SeedAsync(roleManager);

	// Create admin user if missing
	if(userManager.Users.All(u => u.Email != "admin@example.com"))
	{
		var admin = new ApplicationUser
		{
			UserName = "admin@example.com",
			Email = "admin@example.com",
			Name = "Admin",
			Role = UserRole.Admin,
			EmailConfirmed = true
		};
		await userManager.CreateAsync(admin, "admin");
		await userManager.AddToRoleAsync(admin, UserRole.Admin.ToString());
	}
}

// Middleware
app.UseHttpsRedirection();
app.UseAuthentication(); // must be before Authorization
app.UseAuthorization();
app.MapControllers();

app.Run();
