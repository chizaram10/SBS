using SBS.Domain.Common;

namespace SBS.Domain.Events;

public record SubscriptionActivated(
    Guid SubscriptionId,
    Guid CustomerId,
    Money Price,
    DateTime ActivatedAt) : IDomainEvent;
