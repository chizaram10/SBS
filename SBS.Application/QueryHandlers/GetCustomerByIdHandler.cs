using MediatR;
using SBS.Application.DTOs;
using SBS.Application.Queries;
using SBS.Domain.Interfaces.Repositories;

namespace SBS.Application.QueryHandlers;

public class GetCustomerByIdHandler(ICustomerRepository customers)
    : IRequestHandler<GetCustomerByIdQuery, CustomerDto?>
{
    public async Task<CustomerDto?> Handle(GetCustomerByIdQuery query, CancellationToken ct)
    {
        var customer = await customers.GetByIdAsync(query.CustomerId, ct);
        return customer is null ? null : new CustomerDto(customer.Id, customer.Name, customer.Email.Value);
    }
}
