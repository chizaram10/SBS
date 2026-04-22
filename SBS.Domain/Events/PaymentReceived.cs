using SBS.Domain.Common;
using SBS.Domain.Interfaces;

namespace SBS.Domain.Events;

public record PaymentReceived(
    Guid InvoiceId,
    Guid SubscriptionId,
    Guid CustomerId,
    Money Amount,
    DateTime PaidAt) : IDomainEvent;
