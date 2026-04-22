using MediatR;
using SBS.Application.DTOs;
using SBS.Application.Queries;
using SBS.Domain.Interfaces.Repositories;

namespace SBS.Application.QueryHandlers;

public class GetSubscriptionByIdHandler(ISubscriptionRepository subscriptions)
    : IRequestHandler<GetSubscriptionByIdQuery, SubscriptionDto?>
{
    public async Task<SubscriptionDto?> Handle(GetSubscriptionByIdQuery query, CancellationToken ct)
    {
        var s = await subscriptions.GetByIdAsync(query.SubscriptionId, ct);
        return s is null ? null : new SubscriptionDto(
            s.Id, s.CustomerId, s.Plan.Name.ToString(), s.Plan.Price.Amount, s.Plan.Price.Currency.ToString(),
            s.Plan.Interval.ToString(), s.Status.ToString(), s.StartDate, s.NextBillingDate, s.CancelledAt);
    }
}
