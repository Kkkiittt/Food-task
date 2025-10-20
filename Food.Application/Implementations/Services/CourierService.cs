
using Food.Application.Dtos;
using Food.Application.Interfaces.Data;
using Food.Application.Interfaces.Services;
using Food.Domain.Entities;
using Food.Domain.Enums;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Food.Application.Implementations.Services;

public class CourierService : ICourierService
{
	private readonly IAppDbContext _db;
	private readonly UserManager<ApplicationUser> _user;

	public CourierService(IAppDbContext db, UserManager<ApplicationUser> user)
	{
		_db = db;
		_user = user;
	}

	public async Task<CourierDto> CreateAsync(CourierCreateDto dto)
	{
		var entity = new Courier()
		{
			Status = dto.Status,
			CurrentLocation = dto.CurrentLocation,
			Rating = dto.Rating,
			TransportType = dto.TransportType,
			UserId = dto.UserId,
		};
		_db.Couriers.Add(entity);
		var user = await _user.FindByIdAsync(dto.UserId);
		user.Role = UserRole.Courier;
		await _user.UpdateAsync(user);
		await _db.SaveChangesAsync();
		return new CourierDto()
		{
			Status = entity.Status,
			CurrentLocation = entity.CurrentLocation,
			Rating = entity.Rating,
			TransportType = entity.TransportType,
			UserId = entity.UserId,
		};
	}

	public async Task DeleteAsync(int id)
	{
		var entity = await _db.Couriers.FindAsync(id);
		_db.Couriers.Remove(entity);
		await _db.SaveChangesAsync();
	}

	public async Task<IEnumerable<CourierDto>> GetAsync()
	{
		return await _db.Couriers.Select(c => new CourierDto()
		{
			Status = c.Status,
			CurrentLocation = c.CurrentLocation,
			Rating = c.Rating,
			TransportType = c.TransportType,
			UserId = c.UserId,
			Id = c.Id
		}).ToListAsync();
	}

	public async Task<CourierDto> UpdateAsync(int id, CourierCreateDto dto)
	{
		var entity = await _db.Couriers.FindAsync(id);
		entity.Status = dto.Status;
		entity.CurrentLocation = dto.CurrentLocation;
		entity.Rating = dto.Rating;
		entity.TransportType = dto.TransportType;
		entity.UserId = dto.UserId;
		_db.Couriers.Update(entity);
		await _db.SaveChangesAsync();
		return new CourierDto()
		{
			Status = entity.Status,
			CurrentLocation = entity.CurrentLocation,
			Rating = entity.Rating,
			TransportType = entity.TransportType,
			UserId = entity.UserId,
		};
	}
}