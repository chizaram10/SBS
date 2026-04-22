using SBS.Domain.Aggregates.Subscription;
using SBS.Domain.Common;

namespace SBS.Tests.Domain;

public class BillingPlanTests
{
    [Fact]
    public void Create_SetsPropertiesCorrectly()
    {
        var price = Money.Of(29.99m, "USD");
        var plan = new BillingPlan("Pro", price, BillingInterval.Monthly);

        Assert.Equal("Pro", plan.Name);
        Assert.Equal(price, plan.Price);
        Assert.Equal(BillingInterval.Monthly, plan.Interval);
    }

    [Fact]
    public void Equality_SameValues_AreEqual()
    {
        var plan1 = new BillingPlan("Pro", Money.Of(29.99m), BillingInterval.Monthly);
        var plan2 = new BillingPlan("Pro", Money.Of(29.99m), BillingInterval.Monthly);

        Assert.Equal(plan1, plan2);
    }

    [Fact]
    public void Equality_DifferentName_AreNotEqual()
    {
        var plan1 = new BillingPlan("Pro", Money.Of(29.99m), BillingInterval.Monthly);
        var plan2 = new BillingPlan("Basic", Money.Of(29.99m), BillingInterval.Monthly);

        Assert.NotEqual(plan1, plan2);
    }

    [Fact]
    public void Equality_DifferentPrice_AreNotEqual()
    {
        var plan1 = new BillingPlan("Pro", Money.Of(29.99m), BillingInterval.Monthly);
        var plan2 = new BillingPlan("Pro", Money.Of(39.99m), BillingInterval.Monthly);

        Assert.NotEqual(plan1, plan2);
    }

    [Fact]
    public void Equality_DifferentInterval_AreNotEqual()
    {
        var plan1 = new BillingPlan("Pro", Money.Of(29.99m), BillingInterval.Monthly);
        var plan2 = new BillingPlan("Pro", Money.Of(29.99m), BillingInterval.Yearly);

        Assert.NotEqual(plan1, plan2);
    }
}
