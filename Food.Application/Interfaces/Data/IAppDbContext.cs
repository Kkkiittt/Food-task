using Food.Domain.Entities;

using Microsoft.EntityFrameworkCore;

namespace Food.Application.Interfaces.Data;

public interface IAppDbContext
{
	public DbSet<Restaurant> Restaurants { get; }
	public DbSet<Menu> MenuItems { get; }
	public DbSet<Courier> Couriers { get; }
	public DbSet<Order> Orders { get; }
	public DbSet<OrderDetail> OrderDetails { get; }
	public Task<int> SaveChangesAsync(CancellationToken ct = default);
}