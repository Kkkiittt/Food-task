using Food.Application.Authorization;
using Food.Application.Dtos;
using Food.Application.Interfaces.Services;

using Microsoft.AspNetCore.Mvc;

namespace Food.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class MenuController : ControllerBase
{
	private readonly IMenuService _serv;

	public MenuController(IMenuService serv)
	{
		_serv = serv;
	}
	[HttpPost]
	[PermissionAuthorize(PermissionConstants.Menu.Manage)]
	public async Task<MenuDto> CreateMenu(CreateMenuDto dto)
	{
		return await _serv.CreateMenu(dto);
	}
	[HttpGet]
	[PermissionAuthorize(PermissionConstants.Menu.View)]
	public async Task<IEnumerable<MenuDto>> GetMenu()
	{
		return await _serv.GetMenu();
	}
	[HttpPut("{id}")]
	[PermissionAuthorize(PermissionConstants.Menu.Manage)]
	public async Task<MenuDto> UpdateMenu(int id, CreateMenuDto dto)
	{
		return await _serv.UpdateMenu(id, dto);
	}
	[HttpDelete("{id}")]
	[PermissionAuthorize(PermissionConstants.Menu.Manage)]
	public async Task DeleteMenu(int id)
	{
		await _serv.DeleteMenu(id);
	}
}
