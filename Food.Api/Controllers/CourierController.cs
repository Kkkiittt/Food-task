using Food.Application.Authorization;
using Food.Application.Dtos;
using Food.Application.Interfaces.Services;

using Microsoft.AspNetCore.Mvc;

namespace Food.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class CourierController : ControllerBase
{
	private readonly ICourierService _serv;

	public CourierController(ICourierService serv)
	{
		_serv = serv;
	}
	[HttpGet]
	[PermissionAuthorize(PermissionConstants.Couriers.View)]
	public async Task<IEnumerable<CourierDto>> GetAsync()
	{
		return await _serv.GetAsync();
	}
	[HttpPost]
	[PermissionAuthorize(PermissionConstants.Couriers.Manage)]
	public Task<CourierDto> CreateAsync(CourierCreateDto dto)
	{
		return _serv.CreateAsync(dto);
	}
	[HttpPut("{id}")]
	[PermissionAuthorize(PermissionConstants.Couriers.Manage)]
	public Task<CourierDto> UpdateAsync(int id, CourierCreateDto dto)
	{
		return _serv.UpdateAsync(id, dto);
	}
	[HttpDelete("{id}")]
	[PermissionAuthorize(PermissionConstants.Couriers.Manage)]
	public Task DeleteAsync(int id)
	{
		return _serv.DeleteAsync(id);
	}
}
