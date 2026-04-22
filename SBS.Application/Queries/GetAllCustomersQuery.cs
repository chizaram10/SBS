using MediatR;

namespace SBS.Application.Queries;

public record GetAllCustomersQuery : IRequest<List<CustomerDto>>;

public record CustomerDto(
    Guid Id,
    string Name,
    string Email);
