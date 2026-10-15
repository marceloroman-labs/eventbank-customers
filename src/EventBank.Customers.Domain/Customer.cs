using EventBank.BuildingBlocks.Domain;
using EventBank.Customers.Domain.Events;

namespace EventBank.Customers.Domain;

public sealed class Customer : AggregateRoot<CustomerId>
{
    public const int MinimumAge = 18;
    private const int MinimumReasonLength = 5;

    private Customer()
    {
    }

    public FullName FullName { get; private set; } = null!;

    public string Email { get; private set; } = string.Empty;

    public Cpf Cpf { get; private set; } = null!;

    public DateOnly BirthDate { get; private set; }

    public PhoneNumber Phone { get; private set; } = null!;

    public CustomerStatus Status { get; private set; }

    public string? RejectionReason { get; private set; }

    public static Customer Register(
        CustomerId id,
        FullName fullName,
        string email,
        Cpf cpf,
        DateOnly birthDate,
        PhoneNumber phone,
        DateOnly today)
    {
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@', StringComparison.Ordinal))
        {
            throw CustomerErrors.InvalidEmail();
        }

        if (birthDate > today)
        {
            throw CustomerErrors.InvalidBirthDate();
        }

        if (AgeOn(birthDate, today) < MinimumAge)
        {
            throw CustomerErrors.Underage(MinimumAge);
        }

        var customer = new Customer();
        customer.Raise(new CustomerRegistered(id.Value, fullName.Value, email.Trim().ToLowerInvariant(), cpf.Digits, birthDate, phone.Digits));
        return customer;
    }

    public void Approve(Guid reviewerId)
    {
        EnsurePendingReview();
        Raise(new CustomerApproved(Id.Value, reviewerId, FullName.Value, Email, Cpf.Digits));
    }

    public void Reject(Guid reviewerId, string? reason)
    {
        EnsurePendingReview();
        var trimmed = reason?.Trim() ?? string.Empty;
        if (trimmed.Length < MinimumReasonLength)
        {
            throw CustomerErrors.ReasonRequired();
        }

        Raise(new CustomerRejected(Id.Value, reviewerId, trimmed, FullName.Value, Email));
    }

    protected override void Apply(IDomainEvent domainEvent)
    {
        switch (domainEvent)
        {
            case CustomerRegistered registered:
                Id = new CustomerId(registered.CustomerId);
                FullName = FullName.Restore(registered.FullName);
                Email = registered.Email;
                Cpf = Cpf.Restore(registered.Cpf);
                BirthDate = registered.BirthDate;
                Phone = PhoneNumber.Restore(registered.Phone);
                Status = CustomerStatus.PendingReview;
                break;
            case CustomerApproved:
                Status = CustomerStatus.Approved;
                break;
            case CustomerRejected rejected:
                Status = CustomerStatus.Rejected;
                RejectionReason = rejected.Reason;
                break;
            default:
                throw new InvalidOperationException($"{nameof(Customer)} cannot apply {domainEvent.GetType().Name}.");
        }
    }

    private static int AgeOn(DateOnly birthDate, DateOnly today)
    {
        var age = today.Year - birthDate.Year;
        return birthDate > today.AddYears(-age) ? age - 1 : age;
    }

    private void EnsurePendingReview()
    {
        if (Status != CustomerStatus.PendingReview)
        {
            throw CustomerErrors.AlreadyReviewed(Status);
        }
    }
}
