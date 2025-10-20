
using Food.Application.Dtos;
using Food.Application.Interfaces.Data;
using Food.Application.Interfaces.Services;
using Food.Domain.Entities;

using Microsoft.EntityFrameworkCore;

namespace Food.Application.Implementations.Services;

public class MenuService : IMenuService
{
	private readonly IAppDbContext _db;

	public MenuService(IAppDbContext db)
	{
		_db = db;
	}

	public async Task<MenuDto> CreateMenu(CreateMenuDto dto)
	{
		var entity = new Menu()
		{
			Description = dto.Description,
			IsAvailable = dto.IsAvailable,
			Name = dto.Name,
			RestaurantId = dto.RestaurantId,
			PhotoUrl = dto.PhotoUrl,
			PreparationTime = dto.PreparationTime,
			Price = dto.Price,
			Weight = dto.Weight
		};
		_db.MenuItems.Add(entity);
		await _db.SaveChangesAsync();

		return new MenuDto()
		{
			Id = entity.Id,
			Description = entity.Description,
			IsAvailable = entity.IsAvailable,
			Name = entity.Name,
			RestaurantId = entity.RestaurantId,
			PhotoUrl = entity.PhotoUrl,
			PreparationTime = entity.PreparationTime,
			Price = entity.Price,
			Weight = entity.Weight
		};
	}

	public async Task DeleteMenu(int id)
	{
		var entity = await _db.MenuItems.FindAsync(id);
		_db.MenuItems.Remove(entity);
		await _db.SaveChangesAsync();
	}

	public async Task<IEnumerable<MenuDto>> GetMenu()
	{
		return await _db.MenuItems.Select(x => new MenuDto()
		{
			Id = x.Id,
			Description = x.Description,
			IsAvailable = x.IsAvailable,
			Name = x.Name,
			RestaurantId = x.RestaurantId,
			PhotoUrl = x.PhotoUrl,
			PreparationTime = x.PreparationTime,
			Price = x.Price,
			Weight = x.Weight
		}).ToListAsync();
	}

	public async Task<MenuDto> UpdateMenu(int id, CreateMenuDto dto)
	{
		var entity = await _db.MenuItems.FindAsync(id);
		entity.Description = dto.Description;
		entity.IsAvailable = dto.IsAvailable;
		entity.Name = dto.Name;
		entity.RestaurantId = dto.RestaurantId;
		entity.PhotoUrl = dto.PhotoUrl;
		entity.PreparationTime = dto.PreparationTime;
		entity.Price = dto.Price;
		entity.Weight = dto.Weight;
		await _db.SaveChangesAsync();

		return new MenuDto()
		{
			Id = entity.Id,
			Description = entity.Description,
			IsAvailable = entity.IsAvailable,
			Name = entity.Name,
			RestaurantId = entity.RestaurantId,
			PhotoUrl = entity.PhotoUrl,
			PreparationTime = entity.PreparationTime,
			Price = entity.Price,
			Weight = entity.Weight
		};
	}
}