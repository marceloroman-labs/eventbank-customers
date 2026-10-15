using EventBank.BuildingBlocks.EventSourcing.Subscriptions;
using Microsoft.EntityFrameworkCore;

namespace EventBank.Customers.Infrastructure.Persistence;

public sealed class CustomersDbContext(DbContextOptions<CustomersDbContext> options) : DbContext(options)
{
    public DbSet<CustomerSummary> Customers => Set<CustomerSummary>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.AddSubscriptionCheckpoints();

        modelBuilder.Entity<CustomerSummary>(customer =>
        {
            customer.ToTable("customers");
            customer.HasKey(entry => entry.Id);
            customer.HasIndex(entry => entry.Cpf).IsUnique();
            customer.HasIndex(entry => entry.Status);
            customer.Property(entry => entry.FullName).HasMaxLength(120);
            customer.Property(entry => entry.Email).HasMaxLength(200);
            customer.Property(entry => entry.Cpf).HasMaxLength(11);
            customer.Property(entry => entry.Phone).HasMaxLength(11);
            customer.Property(entry => entry.Status).HasMaxLength(20);
            customer.Property(entry => entry.RejectionReason).HasMaxLength(500);
        });
    }
}
