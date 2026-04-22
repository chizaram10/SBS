using MediatR;
using SBS.Application.DTOs;

namespace SBS.Application.Queries;

public record GetCustomerByIdQuery(Guid CustomerId) : IRequest<CustomerDto?>;
