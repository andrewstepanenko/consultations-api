namespace MiniProject.Domain;

/// <summary>
/// Консультація викладача. Усі правила запису зібрані тут:
/// студент не записується двічі, кількість записів не перевищує місткість,
/// у закриту консультацію або таку, що вже почалася, записатися не можна.
/// </summary>
public class Consultation
{
    public const int MaxSubjectLength = 100;
    public const int MaxTeacherLength = 100;
    public const int MaxCapacity = 100;

    private readonly List<ConsultationBooking> _bookings;

    public Guid Id { get; }
    public string Subject { get; }
    public string Teacher { get; }
    public DateTime StartsAtUtc { get; }
    public int Capacity { get; }
    public ConsultationStatus Status { get; private set; }

    public IReadOnlyList<ConsultationBooking> Bookings => _bookings;
    public int FreePlaces => Capacity - _bookings.Count;

    private Consultation(
        Guid id, string subject, string teacher, DateTime startsAtUtc, int capacity,
        ConsultationStatus status, IEnumerable<ConsultationBooking> bookings)
    {
        Id = id;
        Subject = subject;
        Teacher = teacher;
        StartsAtUtc = startsAtUtc;
        Capacity = capacity;
        Status = status;
        _bookings = bookings.ToList();
    }

    public static Consultation Create(
        string? subject, string? teacher, DateTime startsAtUtc, int capacity, DateTime nowUtc)
    {
        var validSubject = Guard.Text(subject, "Предмет", MaxSubjectLength);
        var validTeacher = Guard.Text(teacher, "Викладач", MaxTeacherLength);

        if (capacity is < 1 or > MaxCapacity)
            throw new DomainValidationException($"Місткість: значення від 1 до {MaxCapacity}.");
        if (startsAtUtc <= nowUtc)
            throw new DomainValidationException("Час початку має бути в майбутньому.");

        return new Consultation(
            Guid.NewGuid(), validSubject, validTeacher, startsAtUtc, capacity, ConsultationStatus.Open, []);
    }

    /// <summary>Відновлює консультацію зі сховища, не застосовуючи правил створення.</summary>
    public static Consultation Restore(
        Guid id, string subject, string teacher, DateTime startsAtUtc, int capacity,
        ConsultationStatus status, IEnumerable<ConsultationBooking> bookings) =>
        new(id, subject, teacher, startsAtUtc, capacity, status, bookings);

    public ConsultationBooking Book(string? studentNumber, string? studentName, DateTime nowUtc)
    {
        // спершу дані (400), потім стан (409); список змінюється лише після всіх перевірок
        var booking = ConsultationBooking.Create(studentNumber, studentName, nowUtc);

        if (Status == ConsultationStatus.Closed)
            throw new DomainConflictException("Запис на консультацію закрито.");
        if (StartsAtUtc <= nowUtc)
            throw new DomainConflictException("Консультація вже почалася.");
        if (_bookings.Any(b => b.StudentNumber == booking.StudentNumber))
            throw new DomainConflictException("Студент уже записаний на цю консультацію.");
        if (FreePlaces <= 0)
            throw new DomainConflictException("Вільних місць немає.");

        _bookings.Add(booking);
        return booking;
    }

    public void Close()
    {
        if (Status == ConsultationStatus.Closed)
            throw new DomainConflictException("Запис на консультацію вже закрито.");

        Status = ConsultationStatus.Closed;
    }
}
