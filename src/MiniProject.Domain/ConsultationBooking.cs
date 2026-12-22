namespace MiniProject.Domain;

/// <summary>Запис одного студента на консультацію.</summary>
public class ConsultationBooking
{
    public const int MaxStudentNumberLength = 20;
    public const int MaxStudentNameLength = 100;

    public Guid Id { get; }
    public string StudentNumber { get; }
    public string StudentName { get; }
    public DateTime CreatedAtUtc { get; }

    private ConsultationBooking(Guid id, string studentNumber, string studentName, DateTime createdAtUtc)
    {
        Id = id;
        StudentNumber = studentNumber;
        StudentName = studentName;
        CreatedAtUtc = createdAtUtc;
    }

    // internal: новий запис створює лише Consultation.Book, де перевіряються правила
    internal static ConsultationBooking Create(string? studentNumber, string? studentName, DateTime nowUtc)
    {
        // "ab-1" та " AB-1 " - той самий студент
        var number = Guard.Text(studentNumber, "Номер студентського квитка", MaxStudentNumberLength)
            .ToUpperInvariant();
        var name = Guard.Text(studentName, "ПІБ студента", MaxStudentNameLength);

        return new ConsultationBooking(Guid.NewGuid(), number, name, nowUtc);
    }

    /// <summary>Відновлює запис, прочитаний зі сховища.</summary>
    public static ConsultationBooking Restore(
        Guid id, string studentNumber, string studentName, DateTime createdAtUtc) =>
        new(id, studentNumber, studentName, createdAtUtc);
}
