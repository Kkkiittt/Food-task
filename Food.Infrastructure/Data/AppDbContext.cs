namespace Food.Infrastructure.Data;

using Food.Application.Interfaces.Data;
using Food.Domain.Entities;
using Food.Domain.Enums;

using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

public class AppDbContext : IdentityDbContext<ApplicationUser>, IAppDbContext
{
	public AppDbContext(DbContextOptions<AppDbContext> options)
		: base(options)
	{
	}

	// DbSets for your custom entities
	public DbSet<Restaurant> Restaurants => Set<Restaurant>();
	public DbSet<Menu> MenuItems => Set<Menu>();
	public DbSet<Courier> Couriers => Set<Courier>();
	public DbSet<Order> Orders => Set<Order>();
	public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();

	protected override void OnModelCreating(ModelBuilder builder)
	{
		base.OnModelCreating(builder);

		// Configure ApplicationUser (IdentityUser extension)
		builder.Entity<ApplicationUser>(entity =>
		{
			entity.Property(u => u.Name).IsRequired().HasMaxLength(100);
			entity.Property(u => u.Phone).HasMaxLength(20);
			entity.Property(u => u.Address).HasMaxLength(200);
			entity.Property(u => u.Role).HasDefaultValue(UserRole.Client);
		});

		// Restaurant
		builder.Entity<Restaurant>(entity =>
		{
			entity.Property(r => r.Name).IsRequired().HasMaxLength(100);
			entity.Property(r => r.Address).IsRequired();
			entity.Property(r => r.Rating).HasPrecision(2, 1); // e.g., 4.5
			entity.Property(r => r.WorkingHours).HasMaxLength(100);
			entity.Property(r => r.Description).HasMaxLength(1000);
			entity.Property(r => r.ContactPhone).HasMaxLength(20);
			entity.Property(r => r.MinOrderAmount).HasPrecision(18, 2);
			entity.Property(r => r.DeliveryPrice).HasPrecision(18, 2);
		});

		// Menu
		builder.Entity<Menu>(entity =>
		{
			entity.Property(m => m.Name).IsRequired().HasMaxLength(100);
			entity.Property(m => m.Description).HasMaxLength(1000);
			entity.Property(m => m.Price).HasPrecision(18, 2);
			entity.Property(m => m.Category).HasMaxLength(50);
			entity.Property(m => m.PhotoUrl).HasMaxLength(500);
		});

		// Courier
		builder.Entity<Courier>(entity =>
		{
			entity.Property(c => c.CurrentLocation).HasMaxLength(200);
			entity.Property(c => c.Rating).HasPrecision(2, 1);
		});

		// Order
		builder.Entity<Order>(entity =>
		{
			entity.Property(o => o.DeliveryAddress).IsRequired();
			entity.Property(o => o.TotalAmount).HasPrecision(18, 2);
		});

		// OrderDetail
		builder.Entity<OrderDetail>(entity =>
		{
			entity.Property(od => od.Price).HasPrecision(18, 2);
			entity.Property(od => od.SpecialInstructions).HasMaxLength(500);
		});

		// Relationships
		builder.Entity<Menu>()
			.HasOne(m => m.Restaurant)
			.WithMany(r => r.MenuItems)
			.HasForeignKey(m => m.RestaurantId)
			.OnDelete(DeleteBehavior.Cascade);

		builder.Entity<Courier>()
			.HasOne(c => c.User)
			.WithOne()
			.HasForeignKey<Courier>(c => c.UserId)
			.OnDelete(DeleteBehavior.Cascade);

		builder.Entity<Order>()
			.HasOne(o => o.User)
			.WithMany()
			.HasForeignKey(o => o.UserId)
			.OnDelete(DeleteBehavior.Restrict); // Don't delete user if order exists

		builder.Entity<Order>()
			.HasOne(o => o.Restaurant)
			.WithMany()
			.HasForeignKey(o => o.RestaurantId)
			.OnDelete(DeleteBehavior.Restrict);

		builder.Entity<Order>()
			.HasOne(o => o.Courier)
			.WithMany()
			.HasForeignKey(o => o.CourierId)
			.OnDelete(DeleteBehavior.SetNull);

		builder.Entity<OrderDetail>()
			.HasOne(od => od.Order)
			.WithMany(o => o.OrderDetails)
			.HasForeignKey(od => od.OrderId)
			.OnDelete(DeleteBehavior.Cascade);

		builder.Entity<OrderDetail>()
			.HasOne(od => od.MenuItem)
			.WithMany()
			.HasForeignKey(od => od.MenuItemId)
			.OnDelete(DeleteBehavior.Restrict);
	}
}