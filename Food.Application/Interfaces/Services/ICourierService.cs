using Food.Application.Dtos;

namespace Food.Application.Interfaces.Services;

public interface ICourierService
{
	public Task<IEnumerable<CourierDto>> GetAsync();
	public Task<CourierDto> CreateAsync(CourierCreateDto dto);
	public Task<CourierDto> UpdateAsync(int id, CourierCreateDto dto);
	public Task DeleteAsync(int id);
}