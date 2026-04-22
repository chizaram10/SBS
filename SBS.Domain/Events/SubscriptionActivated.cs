using SBS.Domain.Common;
using SBS.Domain.Interfaces;

namespace SBS.Domain.Events;

public record SubscriptionActivated(
    Guid SubscriptionId,
    Guid CustomerId,
    Money Price,
    DateTime ActivatedAt) : IDomainEvent;
