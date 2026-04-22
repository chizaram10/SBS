using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SBS.Domain.Interfaces;
using SBS.Domain.Repositories;

namespace SBS.Infrastructure.BackgroundJobs;

public class BillingCycleJob(IServiceScopeFactory scopeFactory, ILogger<BillingCycleJob> logger)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(1));
        while (await timer.WaitForNextTickAsync(ct))
            await RunAsync(ct);
    }

    private async Task RunAsync(CancellationToken ct)
    {
        using var scope = scopeFactory.CreateScope();
        var subscriptions = scope.ServiceProvider.GetRequiredService<ISubscriptionRepository>();
        var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

        var due = await subscriptions.GetActiveDueAsync(DateTime.UtcNow, ct);
        if (due.Count == 0) return;

        logger.LogInformation("Billing cycle: {Count} subscription(s) due", due.Count);

        foreach (var sub in due)
        {
            try
            {
                sub.AdvanceBillingCycle();
                logger.LogDebug("Advanced billing cycle for subscription {SubscriptionId}", sub.Id);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to advance billing cycle for subscription {SubscriptionId}", sub.Id);
            }
        }

        await uow.SaveChangesAsync(ct);
    }
}
