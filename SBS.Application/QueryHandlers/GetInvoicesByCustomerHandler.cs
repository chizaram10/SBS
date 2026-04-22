using MediatR;
using SBS.Application.DTOs;
using SBS.Application.Queries;
using SBS.Domain.Interfaces.Repositories;

namespace SBS.Application.QueryHandlers;

public class GetInvoicesByCustomerHandler(IInvoiceRepository invoices)
    : IRequestHandler<GetInvoicesByCustomerQuery, List<InvoiceDto>>
{
    public async Task<List<InvoiceDto>> Handle(GetInvoicesByCustomerQuery query, CancellationToken ct)
    {
        var result = await invoices.GetByCustomerIdAsync(query.CustomerId, ct);
        return result.Select(i => new InvoiceDto(
            i.Id, i.SubscriptionId, i.Amount.Amount, i.Amount.Currency.ToString(),
            i.Status.ToString(), i.DueDate, i.PaidAt)).ToList();
    }
}
