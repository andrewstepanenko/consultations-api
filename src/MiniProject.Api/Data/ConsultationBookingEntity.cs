namespace MiniProject.Api.Data;

/// <summary>Рядок таблиці ConsultationBookings.</summary>
public class ConsultationBookingEntity
{
    public Guid Id { get; set; }
    public Guid ConsultationId { get; set; }
    public required string StudentNumber { get; set; }
    public required string StudentName { get; set; }
    public DateTime CreatedAtUtc { get; set; }

    public ConsultationEntity? Consultation { get; set; }
}
