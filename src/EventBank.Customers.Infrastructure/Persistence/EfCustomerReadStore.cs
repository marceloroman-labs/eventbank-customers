using EventBank.Customers.Application.Queries;
using Microsoft.EntityFrameworkCore;

namespace EventBank.Customers.Infrastructure.Persistence;

public sealed class EfCustomerReadStore(CustomersDbContext dbContext) : ICustomerReadStore
{
    public Task<CustomerView?> Find(Guid customerId, CancellationToken cancellationToken) =>
        Views(dbContext.Customers.AsNoTracking().Where(customer => customer.Id == customerId)).FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyList<CustomerView>> List(string? status, CancellationToken cancellationToken)
    {
        var customers = dbContext.Customers.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(status))
        {
            customers = customers.Where(customer => customer.Status == status);
        }

        return await Views(customers.OrderBy(customer => customer.RegisteredAt)).ToListAsync(cancellationToken);
    }

    public Task<bool> IsCpfTaken(string cpf, CancellationToken cancellationToken) =>
        dbContext.Customers.AnyAsync(customer => customer.Cpf == cpf, cancellationToken);

    private static IQueryable<CustomerView> Views(IQueryable<CustomerSummary> customers) =>
        customers.Select(customer => new CustomerView(
            customer.Id,
            customer.FullName,
            customer.Email,
            customer.Cpf,
            customer.BirthDate,
            customer.Phone,
            customer.Status,
            customer.RejectionReason,
            customer.Version,
            customer.RegisteredAt,
            customer.ReviewedAt));
}
