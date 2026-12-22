namespace MiniProject.Domain;

/// <summary>Некоректні вхідні дані. API повертає 400.</summary>
public class DomainValidationException(string message) : Exception(message);

/// <summary>Дія суперечить поточному стану об'єкта. API повертає 409.</summary>
public class DomainConflictException(string message) : Exception(message);
