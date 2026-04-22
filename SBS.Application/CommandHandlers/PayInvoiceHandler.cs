using MediatR;
using Microsoft.Extensions.Logging;
using SBS.Application.Commands;
using SBS.Domain.Interfaces.Repositories;
using SBS.Domain.Interfaces.Services;

namespace SBS.Application.CommandHandlers;

public class PayInvoiceHandler(
    IInvoiceRepository invoices,
    IIdempotencyService idempotency,
    IUnitOfWork uow,
    ILogger<PayInvoiceHandler> logger) : IRequestHandler<PayInvoiceCommand>
{
    public async Task Handle(PayInvoiceCommand cmd, CancellationToken ct)
    {
        if (await idempotency.ExistsAsync(cmd.IdempotencyKey, cmd.RequestPath, ct))
        {
            logger.LogInformation("Idempotent replay for key {Key}", cmd.IdempotencyKey);
            return;
        }

        var invoice = await invoices.GetByIdAsync(cmd.InvoiceId, ct)
            ?? throw new InvalidOperationException($"Invoice {cmd.InvoiceId} not found.");

        invoice.Pay(DateTime.UtcNow);
        await idempotency.StoreAsync<object>(cmd.IdempotencyKey, cmd.RequestPath, null!, ct);
        await uow.SaveChangesAsync(ct);

        logger.LogInformation("Invoice {InvoiceId} paid", cmd.InvoiceId);
    }
}
