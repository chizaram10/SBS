using SBS.Domain.Common;
using SBS.Domain.Events;

namespace SBS.Domain.Aggregates.Invoice;

public class Invoice : Entity
{
    public Guid SubscriptionId { get; private set; }
    public Guid CustomerId { get; private set; }
    public Money Amount { get; private set; }
    public InvoiceStatus Status { get; private set; }
    public DateTime DueDate { get; private set; }
    public DateTime? PaidAt { get; private set; }

#pragma warning disable CS8618
    private Invoice() { }
#pragma warning restore CS8618

    public static Invoice Create(Guid id, Guid subscriptionId, Guid customerId, Money amount, DateTime dueDate)
        => new()
        {
            Id = id,
            SubscriptionId = subscriptionId,
            CustomerId = customerId,
            Amount = amount,
            Status = InvoiceStatus.Pending,
            DueDate = dueDate
        };

    public void Pay(DateTime paidAt)
    {
        if (Status == InvoiceStatus.Paid)
            throw new InvalidOperationException("Invoice has already been paid.");
        Status = InvoiceStatus.Paid;
        PaidAt = paidAt;
        RaiseDomainEvent(new PaymentReceived(Id, SubscriptionId, CustomerId, Amount, paidAt));
    }
}
