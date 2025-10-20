using Food.Application.Authorization;
using Food.Application.Dtos;
using Food.Application.Interfaces.Services;

using Microsoft.AspNetCore.Mvc;

namespace Food.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class RestaurantController : ControllerBase
{
	private readonly IRestaurantService _serv;

	public RestaurantController(IRestaurantService serv)
	{
		_serv = serv;
	}
	[HttpGet("{id}")]
	[PermissionAuthorize(PermissionConstants.Restaurants.View)]
	public async Task<RestaurantDto> GetRestaurantByIdAsync(int id)
	{
		return await _serv.GetRestaurantByIdAsync(id);
	}
	[HttpGet]
	[PermissionAuthorize(PermissionConstants.Restaurants.View)]
	public async Task<IEnumerable<RestaurantDto>> GetRestaurantsAsync()
	{
		return await _serv.GetRestaurantsAsync();
	}
	[HttpPost]
	[PermissionAuthorize(PermissionConstants.Restaurants.Manage)]
	public async Task<RestaurantDto> CreateRestaurantAsync(CreateRestaurantDto restaurant)
	{
		return await _serv.CreateRestaurantAsync(restaurant);
	}
	[HttpPut("{id}")]
	[PermissionAuthorize(PermissionConstants.Restaurants.Manage)]
	public async Task<RestaurantDto> UpdateRestaurantAsync(int id, CreateRestaurantDto restaurant)
	{
		return await _serv.UpdateRestaurantAsync(id, restaurant);
	}
	[HttpDelete("{id}")]
	[PermissionAuthorize(PermissionConstants.Restaurants.Manage)]
	public async Task DeleteRestaurantAsync(int id)
	{
		await _serv.DeleteRestaurantAsync(id);
	}
}
