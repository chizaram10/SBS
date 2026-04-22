using MediatR;
using Microsoft.Extensions.Logging;
using SBS.Domain.Common;
using SBS.Domain.Events;

namespace SBS.Application.EventHandlers;

public class PaymentReceivedHandler(ILogger<PaymentReceivedHandler> logger)
    : INotificationHandler<DomainEventNotification<PaymentReceived>>
{
    public Task Handle(DomainEventNotification<PaymentReceived> notification, CancellationToken ct)
    {
        logger.LogInformation("Payment received for invoice {InvoiceId}", notification.DomainEvent.InvoiceId);
        return Task.CompletedTask;
    }
}
