using Food.Domain.Enums;

namespace Food.Domain.Entities;

public class Order
{
	public int Id { get; set; }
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

	public ApplicationUser User { get; set; } = null!;
	public Restaurant Restaurant { get; set; } = null!;
	public Courier? Courier { get; set; }
	public ICollection<OrderDetail> OrderDetails { get; } = new List<OrderDetail>();
}