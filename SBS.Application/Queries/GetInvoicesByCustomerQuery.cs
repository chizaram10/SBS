using MediatR;

namespace SBS.Application.Queries;

public record GetInvoicesByCustomerQuery(Guid CustomerId) : IRequest<List<InvoiceDto>>;

public record InvoiceDto(
    Guid Id,
    Guid SubscriptionId,
    decimal Amount,
    string Currency,
    string Status,
    DateTime DueDate,
    DateTime? PaidAt);
