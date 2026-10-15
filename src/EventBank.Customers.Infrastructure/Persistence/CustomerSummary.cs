namespace EventBank.Customers.Infrastructure.Persistence;

public sealed class CustomerSummary
{
    public Guid Id { get; init; }

    public required string FullName { get; init; }

    public required string Email { get; init; }

    public required string Cpf { get; init; }

    public DateOnly BirthDate { get; init; }

    public required string Phone { get; init; }

    public required string Status { get; set; }

    public string? RejectionReason { get; set; }

    public long Version { get; set; }

    public DateTimeOffset RegisteredAt { get; init; }

    public DateTimeOffset? ReviewedAt { get; set; }
}
