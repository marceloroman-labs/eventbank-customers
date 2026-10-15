namespace EventBank.Customers.Application.Queries;

public sealed record CustomerView(
    Guid Id,
    string FullName,
    string Email,
    string Cpf,
    DateOnly BirthDate,
    string Phone,
    string Status,
    string? RejectionReason,
    long Version,
    DateTimeOffset RegisteredAt,
    DateTimeOffset? ReviewedAt);
