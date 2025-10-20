using Food.Domain.Enums;

namespace Food.Application.Dtos;

public class OrderCreateDto
{
	public string UserId { get; set; } = string.Empty;
	public int RestaurantId { get; set; }
	public int? CourierId { get; set; }

	public OrderStatus OrderStatus { get; set; } = OrderStatus.Created;
	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
	public DateTime? DeliveredAt { get; set; }
	public decimal TotalAmount { get; set; }
	public string DeliveryAddress { get; set; } = string.Empty;
	public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.Cash;
	public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;
}