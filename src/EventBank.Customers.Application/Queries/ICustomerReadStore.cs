namespace EventBank.Customers.Application.Queries;

public interface ICustomerReadStore
{
    Task<CustomerView?> Find(Guid customerId, CancellationToken cancellationToken);

    Task<IReadOnlyList<CustomerView>> List(string? status, CancellationToken cancellationToken);

    Task<bool> IsCpfTaken(string cpf, CancellationToken cancellationToken);
}
