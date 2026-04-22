using MediatR;
using SBS.Application.DTOs;

namespace SBS.Application.Queries;

public record GetSubscriptionsByCustomerQuery(Guid CustomerId) : IRequest<List<SubscriptionDto>>;
