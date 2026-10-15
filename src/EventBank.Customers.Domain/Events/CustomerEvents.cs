namespace EventBank.Customers.Domain.Events;

public sealed record CustomerRegistered(
    Guid CustomerId,
    string FullName,
    string Email,
    string Cpf,
    DateOnly BirthDate,
    string Phone) : ICustomerEvent;

public sealed record CustomerApproved(Guid CustomerId, Guid ReviewerId, string FullName, string Email, string Cpf) : ICustomerEvent;

public sealed record CustomerRejected(Guid CustomerId, Guid ReviewerId, string Reason, string FullName, string Email) : ICustomerEvent;
