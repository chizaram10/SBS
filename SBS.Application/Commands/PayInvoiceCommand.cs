using MediatR;

namespace SBS.Application.Commands;

public record PayInvoiceCommand(Guid IdempotencyKey, string RequestPath, Guid InvoiceId) : IRequest;
