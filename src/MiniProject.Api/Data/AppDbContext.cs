using Microsoft.EntityFrameworkCore;
using MiniProject.Domain;

namespace MiniProject.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<ConsultationEntity> Consultations => Set<ConsultationEntity>();
    public DbSet<ConsultationBookingEntity> ConsultationBookings => Set<ConsultationBookingEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ConsultationEntity>(e =>
        {
            e.Property(x => x.Id).ValueGeneratedNever();
            e.Property(x => x.Subject).HasMaxLength(Consultation.MaxSubjectLength);
            e.Property(x => x.Teacher).HasMaxLength(Consultation.MaxTeacherLength);
            e.Property(x => x.Status).HasConversion<string>().HasMaxLength(10);

            e.HasMany(x => x.Bookings)
                .WithOne(x => x.Consultation)
                .HasForeignKey(x => x.ConsultationId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ConsultationBookingEntity>(e =>
        {
            // Id створює домен, а не база
            e.Property(x => x.Id).ValueGeneratedNever();
            e.Property(x => x.StudentNumber).HasMaxLength(ConsultationBooking.MaxStudentNumberLength);
            e.Property(x => x.StudentName).HasMaxLength(ConsultationBooking.MaxStudentNameLength);

            // страховка від подвійного запису при одночасних запитах
            e.HasIndex(x => new { x.ConsultationId, x.StudentNumber }).IsUnique();
        });
    }
}
