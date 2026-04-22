using SBS.Domain.Common;

namespace SBS.Domain.Events;

public record InvoiceGenerated(
    Guid InvoiceId,
    Guid SubscriptionId,
    Guid CustomerId,
    Money Amount,
    DateTime DueDate) : IDomainEvent;
