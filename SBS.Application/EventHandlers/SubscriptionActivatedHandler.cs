using MediatR;
using Microsoft.Extensions.Logging;
using SBS.Domain.Common;
using SBS.Domain.Events;

namespace SBS.Application.EventHandlers;

public class SubscriptionActivatedHandler(ILogger<SubscriptionActivatedHandler> logger)
    : INotificationHandler<DomainEventNotification<SubscriptionActivated>>
{
    public Task Handle(DomainEventNotification<SubscriptionActivated> notification, CancellationToken ct)
    {
        logger.LogInformation("Subscription {SubscriptionId} activated for customer {CustomerId}",
            notification.DomainEvent.SubscriptionId, notification.DomainEvent.CustomerId);
        return Task.CompletedTask;
    }
}
