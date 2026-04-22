using SBS.Domain.Common;
using SBS.Domain.Events;

namespace SBS.Domain.Aggregates.Subscription;

public class Subscription : Entity
{
    public Guid CustomerId { get; private set; }
    public BillingPlan Plan { get; private set; }
    public SubscriptionStatus Status { get; private set; }
    public DateTime StartDate { get; private set; }
    public DateTime? CancelledAt { get; private set; }
    public DateTime NextBillingDate { get; private set; }

#pragma warning disable CS8618
    private Subscription() { }
#pragma warning restore CS8618

    public static Subscription Create(Guid id, Guid customerId, BillingPlan plan, DateTime startDate)
    {
        var sub = new Subscription
        {
            Id = id,
            CustomerId = customerId,
            Plan = plan,
            Status = SubscriptionStatus.Active,
            StartDate = startDate,
            NextBillingDate = startDate.AddMonths(plan.Interval == BillingInterval.Monthly ? 1 : 12)
        };
        sub.RaiseDomainEvent(new SubscriptionActivated(id, customerId, plan.Price, startDate));
        sub.RaiseDomainEvent(new InvoiceGenerated(Guid.NewGuid(), id, customerId, plan.Price, startDate));
        return sub;
    }

    public void Cancel(DateTime cancelledAt)
    {
        if (Status == SubscriptionStatus.Cancelled)
            throw new InvalidOperationException("Subscription is already cancelled.");
        Status = SubscriptionStatus.Cancelled;
        CancelledAt = cancelledAt;
    }

    public void AdvanceBillingCycle()
    {
        if (Status != SubscriptionStatus.Active)
            throw new InvalidOperationException("Cannot advance billing on inactive subscription.");
        NextBillingDate = Plan.Interval == BillingInterval.Monthly
            ? NextBillingDate.AddMonths(1)
            : NextBillingDate.AddYears(1);
        RaiseDomainEvent(new InvoiceGenerated(Guid.NewGuid(), Id, CustomerId, Plan.Price, NextBillingDate));
    }
}
