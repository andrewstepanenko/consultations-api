using MiniProject.Domain;

namespace MiniProject.Api.Contracts;

// Поля nullable, щоб пропущене в JSON значення давало зрозумілу помилку 400, а не 0 чи 0001-01-01.
public record CreateConsultationRequest(string? Subject, string? Teacher, DateTimeOffset? StartsAt, int? Capacity);

public record CreateBookingRequest(string? StudentNumber, string? StudentName);

public record BookingResponse(Guid Id, string StudentNumber, string StudentName, DateTime CreatedAt)
{
    public static BookingResponse From(ConsultationBooking b) =>
        new(b.Id, b.StudentNumber, b.StudentName, b.CreatedAtUtc);
}

public record ConsultationResponse(
    Guid Id, string Subject, string Teacher, DateTime StartsAt, int Capacity, int FreePlaces,
    ConsultationStatus Status, IReadOnlyList<BookingResponse> Bookings)
{
    public static ConsultationResponse From(Consultation c) =>
        new(c.Id, c.Subject, c.Teacher, c.StartsAtUtc, c.Capacity, c.FreePlaces, c.Status,
            c.Bookings.Select(BookingResponse.From).ToList());
}
