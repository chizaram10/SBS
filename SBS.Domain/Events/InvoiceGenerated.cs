using SBS.Domain.Common;
using SBS.Domain.Interfaces;

namespace SBS.Domain.Events;

public record InvoiceGenerated(
    Guid InvoiceId,
    Guid SubscriptionId,
    Guid CustomerId,
    Money Amount,
    DateTime DueDate) : IDomainEvent;
