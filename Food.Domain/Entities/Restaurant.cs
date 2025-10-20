namespace Food.Domain.Entities;

using System.ComponentModel.DataAnnotations;

public class Restaurant
{
	public int Id { get; set; }

	[Required, MaxLength(100)]
	public string Name { get; set; } = string.Empty;

	[Required]
	public string Address { get; set; } = string.Empty;

	public decimal Rating { get; set; }
	public string? WorkingHours { get; set; }
	public string? Description { get; set; }
	public string? ContactPhone { get; set; }
	public bool IsActive { get; set; } = true;
	public decimal MinOrderAmount { get; set; }
	public decimal DeliveryPrice { get; set; }

	public ICollection<Menu> MenuItems { get; } = new List<Menu>();
}