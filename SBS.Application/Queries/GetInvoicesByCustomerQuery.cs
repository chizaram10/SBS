using MediatR;
using SBS.Application.DTOs;

namespace SBS.Application.Queries;

public record GetInvoicesByCustomerQuery(Guid CustomerId) : IRequest<List<InvoiceDto>>;
