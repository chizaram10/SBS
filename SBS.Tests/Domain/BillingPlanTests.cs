using SBS.Domain.Aggregates.Subscription;
using SBS.Domain.Common;
using SBS.Domain.Enums;

namespace SBS.Tests.Domain;

public class BillingPlanTests
{
    [Fact]
    public void Create_SetsPropertiesCorrectly()
    {
        var price = Money.Of(29.99m, Currency.USD);
        var plan = new BillingPlan(PlanName.Pro, price, BillingInterval.Monthly);

        Assert.Equal(PlanName.Pro, plan.Name);
        Assert.Equal(price, plan.Price);
        Assert.Equal(BillingInterval.Monthly, plan.Interval);
    }

    [Fact]
    public void Equality_SameValues_AreEqual()
    {
        var plan1 = new BillingPlan(PlanName.Pro, Money.Of(29.99m), BillingInterval.Monthly);
        var plan2 = new BillingPlan(PlanName.Pro, Money.Of(29.99m), BillingInterval.Monthly);

        Assert.Equal(plan1, plan2);
    }

    [Fact]
    public void Equality_DifferentName_AreNotEqual()
    {
        var plan1 = new BillingPlan(PlanName.Pro, Money.Of(29.99m), BillingInterval.Monthly);
        var plan2 = new BillingPlan(PlanName.Basic, Money.Of(29.99m), BillingInterval.Monthly);

        Assert.NotEqual(plan1, plan2);
    }

    [Fact]
    public void Equality_DifferentPrice_AreNotEqual()
    {
        var plan1 = new BillingPlan(PlanName.Pro, Money.Of(29.99m), BillingInterval.Monthly);
        var plan2 = new BillingPlan(PlanName.Pro, Money.Of(39.99m), BillingInterval.Monthly);

        Assert.NotEqual(plan1, plan2);
    }

    [Fact]
    public void Equality_DifferentInterval_AreNotEqual()
    {
        var plan1 = new BillingPlan(PlanName.Pro, Money.Of(29.99m), BillingInterval.Monthly);
        var plan2 = new BillingPlan(PlanName.Pro, Money.Of(29.99m), BillingInterval.Yearly);

        Assert.NotEqual(plan1, plan2);
    }

    [Fact]
    public void GetNextBillingDate_Monthly_AddsOneMonth()
    {
        var plan = new BillingPlan(PlanName.Pro, Money.Of(29.99m), BillingInterval.Monthly);
        var from = new DateTime(2024, 1, 15, 10, 0, 0, DateTimeKind.Utc);

        Assert.Equal(new DateTime(2024, 2, 15, 10, 0, 0, DateTimeKind.Utc), plan.GetNextBillingDate(from));
    }

    [Fact]
    public void GetNextBillingDate_Yearly_AddsOneYear()
    {
        var plan = new BillingPlan(PlanName.Enterprise, Money.Of(299m), BillingInterval.Yearly);
        var from = new DateTime(2024, 1, 15, 10, 0, 0, DateTimeKind.Utc);

        Assert.Equal(new DateTime(2025, 1, 15, 10, 0, 0, DateTimeKind.Utc), plan.GetNextBillingDate(from));
    }

    [Fact]
    public void GetNextBillingDate_UnknownInterval_DefaultsToMonthly()
    {
        var plan = new BillingPlan(PlanName.Pro, Money.Of(29.99m), (BillingInterval)99);
        var from = new DateTime(2024, 1, 15, 10, 0, 0, DateTimeKind.Utc);

        Assert.Equal(new DateTime(2024, 2, 15, 10, 0, 0, DateTimeKind.Utc), plan.GetNextBillingDate(from));
    }
}
