
using Food.Application.Dtos;
using Food.Application.Interfaces.Data;
using Food.Application.Interfaces.Services;
using Food.Domain.Entities;

using Microsoft.EntityFrameworkCore;

namespace Food.Application.Implementations.Services;

public class RestaurantService : IRestaurantService
{
	private readonly IAppDbContext _db;

	public RestaurantService(IAppDbContext db) => _db = db;

	public async Task<RestaurantDto> CreateRestaurantAsync(CreateRestaurantDto dto)
	{
		Restaurant entity = new()
		{
			Address = dto.Address,
			ContactPhone = dto.ContactPhone,
			Description = dto.Description,
			DeliveryPrice = dto.DeliveryPrice,
			MinOrderAmount = dto.MinOrderAmount,
			Name = dto.Name,
			Rating = dto.Rating,
			WorkingHours = dto.WorkingHours,
		};

		_db.Restaurants.Add(entity);
		await _db.SaveChangesAsync();

		return new RestaurantDto
		{
			Id = entity.Id,
			Address = entity.Address,
			ContactPhone = entity.ContactPhone,
			Description = entity.Description,
			DeliveryPrice = entity.DeliveryPrice,
			MinOrderAmount = entity.MinOrderAmount,
			Name = entity.Name,
			Rating = entity.Rating,
			WorkingHours = entity.WorkingHours,
		};
	}

	public async Task DeleteRestaurantAsync(int restaurantId)
	{
		var entity = await _db.Restaurants.FindAsync(restaurantId);
		_db.Restaurants.Remove(entity);
		await _db.SaveChangesAsync();
	}

	public async Task<RestaurantDto> GetRestaurantByIdAsync(int restaurantId)
	{
		var entity = await _db.Restaurants.FindAsync(restaurantId);

		return new RestaurantDto
		{
			Id = entity.Id,
			Address = entity.Address,
			ContactPhone = entity.ContactPhone ?? "",
			Description = entity.Description ?? "",
			DeliveryPrice = entity.DeliveryPrice,
			MinOrderAmount = entity.MinOrderAmount,
			Name = entity.Name,
			Rating = entity.Rating,
			WorkingHours = entity.WorkingHours ?? "",
		};
	}

	public async Task<IEnumerable<RestaurantDto>> GetRestaurantsAsync()
	{
		return await _db.Restaurants
			.Select(r => new RestaurantDto
			{
				Id = r.Id,
				Address = r.Address,
				ContactPhone = r.ContactPhone ?? "",
				Description = r.Description ?? "",
				DeliveryPrice = r.DeliveryPrice,
				MinOrderAmount = r.MinOrderAmount,
				Name = r.Name,
				Rating = r.Rating,
				WorkingHours = r.WorkingHours ?? "",
			})
			.ToListAsync();
	}

	public async Task<RestaurantDto> UpdateRestaurantAsync(int restaurantId, CreateRestaurantDto restaurant)
	{
		var entity = await _db.Restaurants.FindAsync(restaurantId);
		entity.Address = restaurant.Address;
		entity.ContactPhone = restaurant.ContactPhone;
		entity.Description = restaurant.Description;
		entity.DeliveryPrice = restaurant.DeliveryPrice;
		entity.MinOrderAmount = restaurant.MinOrderAmount;
		entity.Name = restaurant.Name;
		entity.Rating = restaurant.Rating;
		entity.WorkingHours = restaurant.WorkingHours;
		return new RestaurantDto
		{
			Id = entity.Id,
			Address = entity.Address,
			ContactPhone = entity.ContactPhone,
			Description = entity.Description,
			DeliveryPrice = entity.DeliveryPrice,
			MinOrderAmount = entity.MinOrderAmount,
			Name = entity.Name,
			Rating = entity.Rating,
			WorkingHours = entity.WorkingHours,
		};
	}
}