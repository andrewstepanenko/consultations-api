using MiniProject.Domain;

namespace MiniProject.Tests;

public class ConsultationTests
{
    private static readonly DateTime Now = new(2027, 1, 10, 12, 0, 0, DateTimeKind.Utc);

    private static Consultation CreateConsultation(int capacity = 2) =>
        Consultation.Create("Бази даних", "Коваленко О. П.", Now.AddDays(1), capacity, Now);

    [Fact]
    public void Create_WithValidData_ReturnsOpenConsultationWithoutBookings()
    {
        var consultation = CreateConsultation(capacity: 5);

        Assert.Equal(ConsultationStatus.Open, consultation.Status);
        Assert.Empty(consultation.Bookings);
        Assert.Equal(5, consultation.FreePlaces);
    }

    [Theory]
    [InlineData("", 5)]
    [InlineData("   ", 5)]
    [InlineData("Бази даних", 0)]
    [InlineData("Бази даних", -1)]
    [InlineData("Бази даних", 101)]
    public void Create_WithInvalidData_Throws(string subject, int capacity)
    {
        Assert.Throws<DomainValidationException>(() =>
            Consultation.Create(subject, "Коваленко О. П.", Now.AddDays(1), capacity, Now));
    }

    [Fact]
    public void Create_InThePast_Throws()
    {
        Assert.Throws<DomainValidationException>(() =>
            Consultation.Create("Бази даних", "Коваленко О. П.", Now.AddMinutes(-1), 5, Now));
    }

    [Fact]
    public void Book_WithFreePlace_AddsBooking()
    {
        var consultation = CreateConsultation(capacity: 2);

        var booking = consultation.Book("ab-101", "Іваненко Іван", Now);

        Assert.Same(booking, Assert.Single(consultation.Bookings));
        Assert.Equal("AB-101", booking.StudentNumber);
        Assert.Equal(1, consultation.FreePlaces);
    }

    [Fact]
    public void Book_SameStudentTwice_ThrowsAndKeepsOneBooking()
    {
        var consultation = CreateConsultation(capacity: 2);
        consultation.Book("AB-101", "Іваненко Іван", Now);

        // інший регістр і пробіли не роблять студента новим
        Assert.Throws<DomainConflictException>(() => consultation.Book(" ab-101 ", "Іваненко Іван", Now));

        Assert.Single(consultation.Bookings);
    }

    [Fact]
    public void Book_WhenFull_ThrowsAndDoesNotExceedCapacity()
    {
        var consultation = CreateConsultation(capacity: 1);
        consultation.Book("AB-101", "Іваненко Іван", Now);

        Assert.Throws<DomainConflictException>(() => consultation.Book("AB-102", "Петренко Олена", Now));

        Assert.Equal("AB-101", Assert.Single(consultation.Bookings).StudentNumber);
        Assert.Equal(0, consultation.FreePlaces);
    }

    [Fact]
    public void Book_WithoutStudentNumber_ThrowsAndChangesNothing()
    {
        var consultation = CreateConsultation();

        Assert.Throws<DomainValidationException>(() => consultation.Book(" ", "Іваненко Іван", Now));

        Assert.Empty(consultation.Bookings);
    }

    [Fact]
    public void Book_AfterClose_Throws()
    {
        var consultation = CreateConsultation();
        consultation.Close();

        Assert.Throws<DomainConflictException>(() => consultation.Book("AB-101", "Іваненко Іван", Now));

        Assert.Empty(consultation.Bookings);
    }

    [Fact]
    public void Book_AfterStart_Throws()
    {
        var consultation = CreateConsultation();

        Assert.Throws<DomainConflictException>(() =>
            consultation.Book("AB-101", "Іваненко Іван", consultation.StartsAtUtc));
    }

    [Fact]
    public void Close_Twice_ThrowsAndStaysClosed()
    {
        var consultation = CreateConsultation();
        consultation.Close();

        Assert.Throws<DomainConflictException>(consultation.Close);

        Assert.Equal(ConsultationStatus.Closed, consultation.Status);
    }
}
