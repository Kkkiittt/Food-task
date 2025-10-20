namespace Food.Domain.Entities;

using System.ComponentModel.DataAnnotations;

public class Menu
{
	public int Id { get; set; }
	public int RestaurantId { get; set; }

	[Required, MaxLength(100)]
	public string Name { get; set; } = string.Empty;

	public string? Description { get; set; }
	public decimal Price { get; set; }
	public string? Category { get; set; }
	public bool IsAvailable { get; set; } = true;
	public int PreparationTime { get; set; }
	public int Weight { get; set; }
	public string? PhotoUrl { get; set; }

	public Restaurant Restaurant { get; set; } = null!;
}