using MiniProject.Domain;

namespace MiniProject.Api.Data;

/// <summary>Перетворення між предметною моделлю та класами збереження.</summary>
public static class ConsultationMapper
{
    public static Consultation ToDomain(this ConsultationEntity e) =>
        Consultation.Restore(
            e.Id, e.Subject, e.Teacher, AsUtc(e.StartsAtUtc), e.Capacity, e.Status,
            e.Bookings
                .OrderBy(b => b.CreatedAtUtc)
                .Select(b => ConsultationBooking.Restore(
                    b.Id, b.StudentNumber, b.StudentName, AsUtc(b.CreatedAtUtc))));

    public static ConsultationEntity ToEntity(this Consultation c) => new()
    {
        Id = c.Id,
        Subject = c.Subject,
        Teacher = c.Teacher,
        StartsAtUtc = c.StartsAtUtc,
        Capacity = c.Capacity,
        Status = c.Status
    };

    public static ConsultationBookingEntity ToEntity(this ConsultationBooking b, Guid consultationId) => new()
    {
        Id = b.Id,
        ConsultationId = consultationId,
        StudentNumber = b.StudentNumber,
        StudentName = b.StudentName,
        CreatedAtUtc = b.CreatedAtUtc
    };

    // SQLite не зберігає DateTimeKind, тому після читання його треба вказати явно
    private static DateTime AsUtc(DateTime value) => DateTime.SpecifyKind(value, DateTimeKind.Utc);
}
