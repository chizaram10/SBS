using MediatR;
using Microsoft.Extensions.Logging;
using SBS.Domain.Aggregates.Invoice;
using SBS.Domain.Common;
using SBS.Domain.Events;
using SBS.Domain.Interfaces;
using SBS.Domain.Repositories;

namespace SBS.Application.EventHandlers;

public class InvoiceGeneratedHandler(
    IInvoiceRepository invoices,
    IUnitOfWork uow,
    ILogger<InvoiceGeneratedHandler> logger)
    : INotificationHandler<DomainEventNotification<InvoiceGenerated>>
{
    public async Task Handle(DomainEventNotification<InvoiceGenerated> notification, CancellationToken ct)
    {
        var e = notification.DomainEvent;
        var invoice = Invoice.Create(e.InvoiceId, e.SubscriptionId, e.CustomerId, e.Amount, e.DueDate);
        await invoices.AddAsync(invoice, ct);
        await uow.SaveChangesAsync(ct);
        logger.LogInformation("Invoice {InvoiceId} created for subscription {SubscriptionId}",
            invoice.Id, e.SubscriptionId);
    }
}
