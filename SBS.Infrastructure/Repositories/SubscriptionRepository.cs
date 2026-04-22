using Microsoft.EntityFrameworkCore;
using SBS.Domain.Aggregates.Subscription;
using SBS.Domain.Enums;
using SBS.Domain.Interfaces.Repositories;
using SBS.Infrastructure.Persistence;

namespace SBS.Infrastructure.Repositories;

public class SubscriptionRepository(AppDbContext db) : ISubscriptionRepository
{
    public async Task<Subscription?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await db.Subscriptions.FindAsync([id], ct);

    public Task<List<Subscription>> GetAllAsync(CancellationToken ct = default) =>
        db.Subscriptions.ToListAsync(ct);

    public Task<List<Subscription>> GetByCustomerIdAsync(Guid customerId, CancellationToken ct = default) =>
        db.Subscriptions.Where(s => s.CustomerId == customerId).ToListAsync(ct);

    public Task<List<Subscription>> GetActiveDueAsync(DateTime asOf, CancellationToken ct = default) =>
        db.Subscriptions
            .Where(s => s.Status == SubscriptionStatus.Active && s.NextBillingDate <= asOf)
            .ToListAsync(ct);

    public async Task AddAsync(Subscription subscription, CancellationToken ct = default) =>
        await db.Subscriptions.AddAsync(subscription, ct);
}
