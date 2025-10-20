using Food.Application.Dtos;

namespace Food.Application.Interfaces.Services;

public interface IOrderService
{
	public Task<IEnumerable<OrderDto>> GetAsync();
	public Task<OrderDto> CreateAsync(OrderCreateDto dto);
	public Task<OrderDto> UpdateAsync(int id, OrderCreateDto dto);
	public Task DeleteAsync(int id);
}