using MediatR;

namespace SBS.Application.Commands;

public record PayInvoiceCommand(Guid IdempotencyKey, Guid InvoiceId) : IRequest;
