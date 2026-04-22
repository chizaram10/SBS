using MediatR;

namespace SBS.Application.Queries;

public record GetSubscriptionsByCustomerQuery(Guid CustomerId) : IRequest<List<SubscriptionDto>>;
