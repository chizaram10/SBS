using SBS.Domain.Common;

namespace SBS.Domain.Aggregates.Subscription;

public record BillingPlan
{
    public string Name { get; init; } = default!;
    public Money Price { get; init; } = default!;
    public BillingInterval Interval { get; init; }

#pragma warning disable CS8618
    private BillingPlan() { }
#pragma warning restore CS8618

    public BillingPlan(string name, Money price, BillingInterval interval)
    {
        Name = name;
        Price = price;
        Interval = interval;
    }
}
