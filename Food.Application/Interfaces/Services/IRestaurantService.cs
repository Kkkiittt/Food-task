using Food.Application.Dtos;

namespace Food.Application.Interfaces.Services;

public interface IRestaurantService
{
	Task<RestaurantDto> GetRestaurantByIdAsync(int restaurantId);
	Task<IEnumerable<RestaurantDto>> GetRestaurantsAsync();
	Task<RestaurantDto> CreateRestaurantAsync(CreateRestaurantDto restaurant);
	Task<RestaurantDto> UpdateRestaurantAsync(int restaurantId, CreateRestaurantDto restaurant);
	Task DeleteRestaurantAsync(int restaurantId);
}
