using Food.Application.Dtos;

namespace Food.Application.Interfaces.Services;

public interface IMenuService
{
	Task<MenuDto> CreateMenu(CreateMenuDto dto);
	Task<IEnumerable<MenuDto>> GetMenu();
	Task<MenuDto> UpdateMenu(int id, CreateMenuDto dto);
	Task DeleteMenu(int id);
}