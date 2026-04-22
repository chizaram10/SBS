using SBS.Domain.Aggregates.Subscription;

namespace SBS.Domain.Repositories;

public interface ISubscriptionRepository : IRepository<Subscription>
{
    Task<List<Subscription>> GetActiveDueAsync(DateTime asOf, CancellationToken ct = default);
    Task<List<Subscription>> GetByCustomerIdAsync(Guid customerId, CancellationToken ct = default);
}
