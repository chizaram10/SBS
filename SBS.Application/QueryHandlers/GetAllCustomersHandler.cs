using MediatR;
using SBS.Application.DTOs;
using SBS.Application.Queries;
using SBS.Domain.Interfaces.Repositories;

namespace SBS.Application.QueryHandlers;

public class GetAllCustomersHandler(ICustomerRepository customers)
    : IRequestHandler<GetAllCustomersQuery, List<CustomerDto>>
{
    public async Task<List<CustomerDto>> Handle(GetAllCustomersQuery query, CancellationToken ct)
    {
        var result = await customers.GetAllAsync(ct);
        return result.Select(c => new CustomerDto(c.Id, c.Name, c.Email.Value)).ToList();
    }
}
