using MediatR;
using Microsoft.Extensions.Logging;
using SBS.Application.Commands;
using SBS.Application.Interfaces;
using SBS.Domain.Aggregates.Subscription;
using SBS.Domain.Common;
using SBS.Domain.Interfaces.Repositories;
using SBS.Domain.Interfaces.Services;

namespace SBS.Application.CommandHandlers;

public class CreateSubscriptionHandler(
    ISubscriptionRepository subscriptions,
    ICustomerRepository customers,
    IIdempotencyService idempotency,
    IUnitOfWork uow,
    ILogger<CreateSubscriptionHandler> logger) : IRequestHandler<CreateSubscriptionCommand, CommandResult<Guid>>
{
    public async Task<CommandResult<Guid>> Handle(CreateSubscriptionCommand cmd, CancellationToken ct)
    {
        if (await idempotency.ExistsAsync(cmd.IdempotencyKey, cmd.RequestPath, ct))
        {
            logger.LogInformation("Idempotent replay for key {Key}", cmd.IdempotencyKey);
            return new CommandResult<Guid>(await idempotency.GetResultAsync<Guid>(cmd.IdempotencyKey, ct), IsReplay: true);
        }

        var customer = await customers.GetByIdAsync(cmd.CustomerId, ct)
            ?? throw new InvalidOperationException($"Customer {cmd.CustomerId} not found.");

        var plan = new BillingPlan(cmd.PlanName, Money.Of(cmd.Price, cmd.Currency), cmd.Interval);
        var subscription = Subscription.Create(Guid.NewGuid(), customer.Id, plan, DateTime.UtcNow);

        await subscriptions.AddAsync(subscription, ct);
        await idempotency.StoreAsync(cmd.IdempotencyKey, cmd.RequestPath, subscription.Id, ct);
        await uow.SaveChangesAsync(ct);

        logger.LogInformation("Subscription {SubscriptionId} created for customer {CustomerId} on plan {Plan}",
            subscription.Id, customer.Id, cmd.PlanName);
        return new CommandResult<Guid>(subscription.Id, IsReplay: false);
    }
}
