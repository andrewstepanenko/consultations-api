using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniProject.Api.Contracts;
using MiniProject.Api.Data;
using MiniProject.Domain;

namespace MiniProject.Api.Services;

/// <summary>Прикладний сервіс: завантажує дані, викликає домен, зберігає результат.</summary>
public class ConsultationService(AppDbContext db, TimeProvider clock)
{
    private const int SqliteConstraintError = 19;

    private DateTime UtcNow => clock.GetUtcNow().UtcDateTime;

    public async Task<IReadOnlyList<Consultation>> GetAllAsync(ConsultationStatus? status, CancellationToken ct)
    {
        var query = db.Consultations.AsNoTracking().Include(c => c.Bookings).AsQueryable();
        if (status is not null)
            query = query.Where(c => c.Status == status);

        var entities = await query.OrderBy(c => c.StartsAtUtc).ToListAsync(ct);
        return entities.Select(e => e.ToDomain()).ToList();
    }

    public async Task<Consultation?> GetAsync(Guid id, CancellationToken ct)
    {
        var entity = await db.Consultations.AsNoTracking()
            .Include(c => c.Bookings)
            .FirstOrDefaultAsync(c => c.Id == id, ct);
        return entity?.ToDomain();
    }

    public async Task<Consultation> CreateAsync(CreateConsultationRequest request, CancellationToken ct)
    {
        if (request.StartsAt is null)
            throw new DomainValidationException("Час початку: поле обов'язкове.");
        if (request.Capacity is null)
            throw new DomainValidationException("Місткість: поле обов'язкове.");

        var consultation = Consultation.Create(
            request.Subject, request.Teacher, request.StartsAt.Value.UtcDateTime, request.Capacity.Value, UtcNow);

        db.Consultations.Add(consultation.ToEntity());
        await db.SaveChangesAsync(ct);
        return consultation;
    }

    /// <returns>null, якщо консультації не існує.</returns>
    public async Task<ConsultationBooking?> BookAsync(Guid id, CreateBookingRequest request, CancellationToken ct)
    {
        var consultation = await GetAsync(id, ct);
        if (consultation is null)
            return null;

        var booking = consultation.Book(request.StudentNumber, request.StudentName, UtcNow);

        db.ConsultationBookings.Add(booking.ToEntity(id));
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqliteException { SqliteErrorCode: SqliteConstraintError })
        {
            // паралельний запит устиг записати цього студента першим
            throw new DomainConflictException("Студент уже записаний на цю консультацію.");
        }

        return booking;
    }

    /// <returns>null, якщо консультації не існує.</returns>
    public async Task<Consultation?> CloseAsync(Guid id, CancellationToken ct)
    {
        var entity = await db.Consultations
            .Include(c => c.Bookings)
            .FirstOrDefaultAsync(c => c.Id == id, ct);
        if (entity is null)
            return null;

        var consultation = entity.ToDomain();
        consultation.Close();

        entity.Status = consultation.Status;
        await db.SaveChangesAsync(ct);
        return consultation;
    }
}
