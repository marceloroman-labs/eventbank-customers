using EventBank.BuildingBlocks.Domain;

namespace EventBank.Customers.Domain;

public static class CustomerErrors
{
    public static DomainException InvalidCpf() =>
        new("invalid_cpf", "The CPF is not valid.");

    public static DomainException CpfInUse() =>
        new("cpf_in_use", "There is already a customer with this CPF.");

    public static DomainException InvalidName() =>
        new("invalid_name", $"Full name must have a first and a last name and at most {FullName.MaxLength} characters.");

    public static DomainException InvalidPhone() =>
        new("invalid_phone", "Phone must have a two-digit area code and 8 or 9 digits.");

    public static DomainException InvalidEmail() =>
        new("invalid_email", "The account has no valid e-mail address.");

    public static DomainException InvalidBirthDate() =>
        new("invalid_birth_date", "Birth date cannot be in the future.");

    public static DomainException Underage(int minimumAge) =>
        new("underage", $"Customers must be at least {minimumAge} years old.");

    public static DomainException AlreadyRegistered() =>
        new("already_registered", "This user has already applied.");

    public static DomainException AlreadyReviewed(CustomerStatus status) =>
        new("already_reviewed", $"The application was already reviewed: {status}.");

    public static DomainException ReasonRequired() =>
        new("reason_required", "Tell the customer why the application was rejected.");
}
