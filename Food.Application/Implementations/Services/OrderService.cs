
using Food.Application.Dtos;
using Food.Application.Interfaces.Data;
using Food.Application.Interfaces.Services;
using Food.Domain.Entities;

using Microsoft.EntityFrameworkCore;

namespace Food.Application.Implementations.Services;

public class OrderService : IOrderService
{
	private readonly IAppDbContext _db;

	public OrderService(IAppDbContext db) => _db = db;

	public async Task<OrderDto> CreateAsync(OrderCreateDto dto)
	{
		var entity = new Order
		{
			OrderStatus = dto.OrderStatus,
			CourierId = dto.CourierId,
			PaymentStatus = dto.PaymentStatus,
			CreatedAt = dto.CreatedAt,
			DeliveredAt = dto.DeliveredAt,
			RestaurantId = dto.RestaurantId,
			UserId = dto.UserId,
			PaymentMethod = dto.PaymentMethod,
			DeliveryAddress = dto.DeliveryAddress,
			TotalAmount = dto.TotalAmount,
		};

		_db.Orders.Add(entity);
		await _db.SaveChangesAsync();
		return new OrderDto()
		{
			OrderStatus = entity.OrderStatus,
			PaymentStatus = entity.PaymentStatus,
			CreatedAt = entity.CreatedAt,
			DeliveredAt = entity.DeliveredAt,
			RestaurantId = entity.RestaurantId,
			UserId = entity.UserId,
			PaymentMethod = entity.PaymentMethod,
			DeliveryAddress = entity.DeliveryAddress,
			TotalAmount = entity.TotalAmount,
			CourierId = entity.CourierId,
			Id = entity.Id
		};
	}

	public async Task DeleteAsync(int id)
	{
		var entity = await _db.Orders.FindAsync(id);
		_db.Orders.Remove(entity);
		await _db.SaveChangesAsync();
	}

	public async Task<IEnumerable<OrderDto>> GetAsync()
	{
		return await _db.Orders.Select(x => new OrderDto()
		{
			OrderStatus = x.OrderStatus,
			PaymentStatus = x.PaymentStatus,
			CreatedAt = x.CreatedAt,
			DeliveredAt = x.DeliveredAt,
			RestaurantId = x.RestaurantId,
			UserId = x.UserId,
			PaymentMethod = x.PaymentMethod,
			DeliveryAddress = x.DeliveryAddress,
			TotalAmount = x.TotalAmount,
			CourierId = x.CourierId,
			Id = x.Id
		}).ToListAsync();
	}

	public async Task<OrderDto> UpdateAsync(int id, OrderCreateDto dto)
	{
		var entity = await _db.Orders.FindAsync(id);
		entity.OrderStatus = dto.OrderStatus;
		entity.CourierId = dto.CourierId;
		entity.PaymentStatus = dto.PaymentStatus;
		entity.CreatedAt = dto.CreatedAt;
		entity.DeliveredAt = dto.DeliveredAt;
		entity.RestaurantId = dto.RestaurantId;
		entity.UserId = dto.UserId;
		entity.PaymentMethod = dto.PaymentMethod;
		entity.DeliveryAddress = dto.DeliveryAddress;
		entity.TotalAmount = dto.TotalAmount;

		_db.Orders.Update(entity);
		await _db.SaveChangesAsync();
		return new OrderDto()
		{
			OrderStatus = entity.OrderStatus,
			PaymentStatus = entity.PaymentStatus,
			CreatedAt = entity.CreatedAt,
			DeliveredAt = entity.DeliveredAt,
			RestaurantId = entity.RestaurantId,
			UserId = entity.UserId,
			PaymentMethod = entity.PaymentMethod,
			DeliveryAddress = entity.DeliveryAddress,
			TotalAmount = entity.TotalAmount,
			CourierId = entity.CourierId,
			Id = entity.Id
		};
	}
}