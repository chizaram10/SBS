using MediatR;
using SBS.Application.Interfaces;
using SBS.Domain.Aggregates.Subscription;

namespace SBS.Application.Commands;

public record CreateSubscriptionCommand(
    Guid IdempotencyKey,
    Guid CustomerId,
    string PlanName,
    decimal Price,
    string Currency,
    BillingInterval Interval) : IRequest<CommandResult<Guid>>;
