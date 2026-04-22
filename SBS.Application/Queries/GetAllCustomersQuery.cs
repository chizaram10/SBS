using MediatR;
using SBS.Application.DTOs;

namespace SBS.Application.Queries;

public record GetAllCustomersQuery : IRequest<List<CustomerDto>>;
