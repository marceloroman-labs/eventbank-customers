namespace EventBank.Customers.Api.Endpoints;

public sealed record RegisterCustomerRequest(string? FullName, string? Cpf, DateOnly BirthDate, string? Phone);

public sealed record RejectCustomerRequest(string? Reason);
