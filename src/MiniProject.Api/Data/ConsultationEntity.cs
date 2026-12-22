using MiniProject.Domain;

namespace MiniProject.Api.Data;

/// <summary>Рядок таблиці Consultations. Без правил: вони живуть у Domain.</summary>
public class ConsultationEntity
{
    public Guid Id { get; set; }
    public required string Subject { get; set; }
    public required string Teacher { get; set; }
    public DateTime StartsAtUtc { get; set; }
    public int Capacity { get; set; }
    public ConsultationStatus Status { get; set; }

    public List<ConsultationBookingEntity> Bookings { get; set; } = [];
}
