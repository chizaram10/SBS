using MediatR;
using SBS.Application.DTOs;
using SBS.Application.Queries;
using SBS.Domain.Interfaces.Repositories;

namespace SBS.Application.QueryHandlers;

public class GetSubscriptionsByCustomerHandler(ISubscriptionRepository subscriptions)
    : IRequestHandler<GetSubscriptionsByCustomerQuery, List<SubscriptionDto>>
{
    public async Task<List<SubscriptionDto>> Handle(GetSubscriptionsByCustomerQuery query, CancellationToken ct)
    {
        var result = await subscriptions.GetByCustomerIdAsync(query.CustomerId, ct);
        return result.Select(s => new SubscriptionDto(
            s.Id, s.CustomerId, s.Plan.Name.ToString(), s.Plan.Price.Amount, s.Plan.Price.Currency.ToString(),
            s.Plan.Interval.ToString(), s.Status.ToString(), s.StartDate, s.NextBillingDate, s.CancelledAt)).ToList();
    }
}
