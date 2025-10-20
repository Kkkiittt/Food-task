using System.ComponentModel.DataAnnotations;

namespace Food.Application.Dtos;

public class CreateMenuDto
{
	public int RestaurantId { get; set; }

	public string Name { get; set; } = string.Empty;

	public string? Description { get; set; }
	public decimal Price { get; set; }
	public string? Category { get; set; }
	public bool IsAvailable { get; set; } = true;
	public int PreparationTime { get; set; }
	public int Weight { get; set; }
	public string? PhotoUrl { get; set; }
}