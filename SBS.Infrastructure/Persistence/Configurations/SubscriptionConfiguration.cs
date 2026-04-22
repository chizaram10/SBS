using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SBS.Domain.Aggregates.Subscription;

namespace SBS.Infrastructure.Persistence.Configurations;

public class SubscriptionConfiguration : IEntityTypeConfiguration<Subscription>
{
    public void Configure(EntityTypeBuilder<Subscription> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Status).HasConversion<string>();
        builder.OwnsOne(x => x.Plan, plan =>
        {
            plan.Property(v => v.Name).HasConversion<string>().HasMaxLength(100);
            plan.Property(v => v.Interval).HasConversion<string>();
            plan.OwnsOne(v => v.Price, price =>
            {
                price.Property(p => p.Currency).HasConversion<string>();
            });
        });
    }
}
