using SBS.Domain.Aggregates.Subscription;
using SBS.Domain.Common;
using SBS.Domain.Enums;
using SBS.Domain.Events;

namespace SBS.Tests.Domain;

public class SubscriptionTests
{
    [Fact]
    public void Create_SetsPropertiesCorrectly()
    {
        var id = Guid.NewGuid();
        var customerId = Guid.NewGuid();
        var plan = new BillingPlan(PlanName.Pro, Money.Of(29.99m), BillingInterval.Monthly);
        var startDate = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        var sub = Subscription.Create(id, customerId, plan, startDate);

        Assert.Equal(id, sub.Id);
        Assert.Equal(customerId, sub.CustomerId);
        Assert.Equal(plan, sub.Plan);
        Assert.Equal(SubscriptionStatus.Active, sub.Status);
        Assert.Equal(startDate, sub.StartDate);
        Assert.Equal(startDate.AddMonths(1), sub.NextBillingDate);
        Assert.Null(sub.CancelledAt);
    }

    [Fact]
    public void Create_RaisesSubscriptionActivatedEvent()
    {
        var customerId = Guid.NewGuid();
        var plan = new BillingPlan(PlanName.Pro, Money.Of(29.99m), BillingInterval.Monthly);
        var startDate = DateTime.UtcNow;

        var sub = Subscription.Create(Guid.NewGuid(), customerId, plan, startDate);

        Assert.Equal(2, sub.DomainEvents.Count);
        var evt = Assert.IsType<SubscriptionActivated>(sub.DomainEvents[0]);
        Assert.Equal(sub.Id, evt.SubscriptionId);
        Assert.Equal(customerId, evt.CustomerId);
        Assert.Equal(plan.Price, evt.Price);
        Assert.Equal(startDate, evt.ActivatedAt);
        Assert.IsType<InvoiceGenerated>(sub.DomainEvents[1]);
    }

    [Fact]
    public void Cancel_SetsStatusAndTimestamp()
    {
        var sub = CreateActiveSubscription();
        var cancelTime = DateTime.UtcNow;

        sub.Cancel(cancelTime);

        Assert.Equal(SubscriptionStatus.Cancelled, sub.Status);
        Assert.Equal(cancelTime, sub.CancelledAt);
    }

    [Fact]
    public void Cancel_AlreadyCancelled_Throws()
    {
        var sub = CreateActiveSubscription();
        sub.Cancel(DateTime.UtcNow);

        var ex = Assert.Throws<InvalidOperationException>(() => sub.Cancel(DateTime.UtcNow));
        Assert.Contains("already cancelled", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Cancel_DoesNotRaiseDomainEvent()
    {
        var sub = CreateActiveSubscription();
        sub.ClearDomainEvents();

        sub.Cancel(DateTime.UtcNow);

        Assert.Empty(sub.DomainEvents);
    }

    [Fact]
    public void AdvanceBillingCycle_Monthly_AdvancesOneMonth()
    {
        var startDate = new DateTime(2024, 1, 15, 10, 0, 0, DateTimeKind.Utc);
        var sub = Subscription.Create(Guid.NewGuid(), Guid.NewGuid(),
            new BillingPlan(PlanName.Pro, Money.Of(29.99m), BillingInterval.Monthly), startDate);

        sub.ClearDomainEvents();
        sub.AdvanceBillingCycle();

        Assert.Equal(new DateTime(2024, 3, 15, 10, 0, 0, DateTimeKind.Utc), sub.NextBillingDate);
    }

    [Fact]
    public void AdvanceBillingCycle_Yearly_AdvancesOneYear()
    {
        var startDate = new DateTime(2024, 1, 15, 10, 0, 0, DateTimeKind.Utc);
        var sub = Subscription.Create(Guid.NewGuid(), Guid.NewGuid(),
            new BillingPlan(PlanName.Enterprise, Money.Of(299m), BillingInterval.Yearly), startDate);

        sub.ClearDomainEvents();
        sub.AdvanceBillingCycle();

        Assert.Equal(new DateTime(2026, 1, 15, 10, 0, 0, DateTimeKind.Utc), sub.NextBillingDate);
    }

    [Fact]
    public void AdvanceBillingCycle_RaisesInvoiceGeneratedEvent()
    {
        var sub = CreateActiveSubscription();
        sub.ClearDomainEvents();

        sub.AdvanceBillingCycle();

        Assert.Single(sub.DomainEvents);
        var evt = Assert.IsType<InvoiceGenerated>(sub.DomainEvents[0]);
        Assert.Equal(sub.Id, evt.SubscriptionId);
        Assert.Equal(sub.CustomerId, evt.CustomerId);
        Assert.Equal(sub.Plan.Price, evt.Amount);
    }

    [Fact]
    public void AdvanceBillingCycle_OnCancelledSubscription_Throws()
    {
        var sub = CreateActiveSubscription();
        sub.Cancel(DateTime.UtcNow);

        var ex = Assert.Throws<InvalidOperationException>(() => sub.AdvanceBillingCycle());
        Assert.Contains("inactive", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void AdvanceBillingCycle_MultipleTimes_KeepsAdvancing()
    {
        var startDate = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var sub = Subscription.Create(Guid.NewGuid(), Guid.NewGuid(),
            new BillingPlan(PlanName.Pro, Money.Of(29.99m), BillingInterval.Monthly), startDate);

        sub.ClearDomainEvents();
        sub.AdvanceBillingCycle();
        sub.ClearDomainEvents();
        sub.AdvanceBillingCycle();
        sub.ClearDomainEvents();
        sub.AdvanceBillingCycle();

        Assert.Equal(new DateTime(2024, 5, 1, 0, 0, 0, DateTimeKind.Utc), sub.NextBillingDate);
    }

    [Fact]
    public void Create_SetsNextBillingDateToOneMonthAhead()
    {
        var startDate = new DateTime(2024, 1, 15, 10, 0, 0, DateTimeKind.Utc);
        var plan = new BillingPlan(PlanName.Pro, Money.Of(29.99m), BillingInterval.Monthly);

        var sub = Subscription.Create(Guid.NewGuid(), Guid.NewGuid(), plan, startDate);

        Assert.Equal(new DateTime(2024, 2, 15, 10, 0, 0, DateTimeKind.Utc), sub.NextBillingDate);
    }

    [Fact]
    public void Create_Yearly_SetsNextBillingDateToOneYearAhead()
    {
        var startDate = new DateTime(2024, 1, 15, 10, 0, 0, DateTimeKind.Utc);
        var plan = new BillingPlan(PlanName.Enterprise, Money.Of(299m), BillingInterval.Yearly);

        var sub = Subscription.Create(Guid.NewGuid(), Guid.NewGuid(), plan, startDate);

        Assert.Equal(new DateTime(2025, 1, 15, 10, 0, 0, DateTimeKind.Utc), sub.NextBillingDate);
    }

    [Fact]
    public void Create_RaisesInvoiceGeneratedEvent()
    {
        var startDate = new DateTime(2024, 1, 15, 10, 0, 0, DateTimeKind.Utc);
        var plan = new BillingPlan(PlanName.Pro, Money.Of(29.99m), BillingInterval.Monthly);

        var sub = Subscription.Create(Guid.NewGuid(), Guid.NewGuid(), plan, startDate);

        var evt = Assert.IsType<InvoiceGenerated>(sub.DomainEvents[1]);
        Assert.Equal(sub.Id, evt.SubscriptionId);
        Assert.Equal(plan.Price, evt.Amount);
        Assert.Equal(startDate, evt.DueDate);
    }

    private static Subscription CreateActiveSubscription() =>
        Subscription.Create(Guid.NewGuid(), Guid.NewGuid(),
            new BillingPlan(PlanName.Pro, Money.Of(29.99m), BillingInterval.Monthly),
            DateTime.UtcNow);
}
