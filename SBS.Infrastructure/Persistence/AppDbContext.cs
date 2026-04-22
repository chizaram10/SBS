using Microsoft.EntityFrameworkCore;
using SBS.Domain.Aggregates.Customer;
using SBS.Domain.Aggregates.Invoice;
using SBS.Domain.Aggregates.Subscription;
using SBS.Domain.Outbox;
using SBS.Infrastructure.Idempotency;
using SBS.Infrastructure.Persistence.Configurations;

namespace SBS.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Subscription> Subscriptions => Set<Subscription>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();
    public DbSet<IdempotencyRecord> IdempotencyRecords => Set<IdempotencyRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new CustomerConfiguration());
        modelBuilder.ApplyConfiguration(new SubscriptionConfiguration());
        modelBuilder.ApplyConfiguration(new InvoiceConfiguration());
        modelBuilder.Entity<OutboxMessage>().HasKey(x => x.Id);
        modelBuilder.Entity<IdempotencyRecord>().HasKey(x => x.Key);
    }
}
