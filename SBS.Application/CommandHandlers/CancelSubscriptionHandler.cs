using MediatR;
using Microsoft.Extensions.Logging;
using SBS.Application.Commands;
using SBS.Domain.Interfaces;
using SBS.Domain.Repositories;

namespace SBS.Application.CommandHandlers;

public class CancelSubscriptionHandler(
    ISubscriptionRepository subscriptions,
    IUnitOfWork uow,
    ILogger<CancelSubscriptionHandler> logger) : IRequestHandler<CancelSubscriptionCommand>
{
    public async Task Handle(CancelSubscriptionCommand cmd, CancellationToken ct)
    {
        var subscription = await subscriptions.GetByIdAsync(cmd.SubscriptionId, ct)
            ?? throw new InvalidOperationException($"Subscription {cmd.SubscriptionId} not found.");

        subscription.Cancel(DateTime.UtcNow);
        await uow.SaveChangesAsync(ct);

        logger.LogInformation("Subscription {SubscriptionId} cancelled", cmd.SubscriptionId);
    }
}
