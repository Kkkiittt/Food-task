using Food.Application.Authorization;
using Food.Application.Dtos;
using Food.Application.Interfaces.Services;

using Microsoft.AspNetCore.Mvc;

namespace Food.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class OrderController : ControllerBase
{
	private readonly IOrderService _serv;

	public OrderController(IOrderService serv)
	{
		_serv = serv;
	}
	[HttpGet]
	[PermissionAuthorize(PermissionConstants.Orders.View)]
	public async Task<IEnumerable<OrderDto>> GetAsync()
	{
		return await _serv.GetAsync();
	}
	[HttpPost]
	[PermissionAuthorize(PermissionConstants.Orders.Manage)]
	public async Task<OrderDto> CreateAsync(OrderCreateDto dto)
	{
		return await _serv.CreateAsync(dto);
	}
	[HttpPut("{id}")]
	[PermissionAuthorize(PermissionConstants.Orders.Manage)]
	public async Task<OrderDto> UpdateAsync(int id, OrderCreateDto dto)
	{
		return await _serv.UpdateAsync(id, dto);
	}
	[HttpDelete("{id}")]
	[PermissionAuthorize(PermissionConstants.Orders.Manage)]
	public async Task DeleteAsync(int id)
	{
		await _serv.DeleteAsync(id);
	}
}
