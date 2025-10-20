using Food.Domain.Enums;

namespace Food.Application.Dtos;

public class CourierDto
{
	public int Id { get; set; }
	public string UserId { get; set; } = string.Empty;
	public CourierStatus Status { get; set; } = CourierStatus.Active;
	public string? CurrentLocation { get; set; }
	public decimal Rating { get; set; }
	public TransportType TransportType { get; set; }
}