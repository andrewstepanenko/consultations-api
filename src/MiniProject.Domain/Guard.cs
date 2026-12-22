namespace MiniProject.Domain;

internal static class Guard
{
    public static string Text(string? value, string fieldName, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainValidationException($"{fieldName}: поле обов'язкове.");

        var trimmed = value.Trim();
        if (trimmed.Length > maxLength)
            throw new DomainValidationException($"{fieldName}: не більше {maxLength} символів.");

        return trimmed;
    }
}
