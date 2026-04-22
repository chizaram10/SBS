using MediatR;

namespace SBS.Application.Queries;

public record GetCustomerByIdQuery(Guid CustomerId) : IRequest<CustomerDto?>;
