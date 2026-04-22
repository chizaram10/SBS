using MediatR;
using SBS.Application.Interfaces;
using SBS.Domain.Enums;

namespace SBS.Application.Commands;

public record CreateSubscriptionCommand(
    Guid IdempotencyKey,
    string RequestPath,
    Guid CustomerId,
    PlanName PlanName,
    decimal Price,
    Currency Currency,
    BillingInterval Interval) : IRequest<CommandResult<Guid>>;
