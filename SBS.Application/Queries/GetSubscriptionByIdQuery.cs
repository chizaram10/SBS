using MediatR;

namespace SBS.Application.Queries;

public record GetSubscriptionByIdQuery(Guid SubscriptionId) : IRequest<SubscriptionDto?>;

public record SubscriptionDto(
    Guid Id,
    Guid CustomerId,
    string PlanName,
    decimal Price,
    string Currency,
    string Interval,
    string Status,
    DateTime StartDate,
    DateTime NextBillingDate,
    DateTime? CancelledAt);
