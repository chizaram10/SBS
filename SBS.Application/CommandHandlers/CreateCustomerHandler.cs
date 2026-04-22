using MediatR;
using Microsoft.Extensions.Logging;
using SBS.Application.Commands;
using SBS.Application.Responses;
using SBS.Domain.Aggregates.Customer;
using SBS.Domain.Interfaces.Repositories;
using SBS.Domain.Interfaces.Services;

namespace SBS.Application.CommandHandlers;

public class CreateCustomerHandler(
    ICustomerRepository customers,
    IIdempotencyService idempotency,
    IUnitOfWork uow,
    ILogger<CreateCustomerHandler> logger) : IRequestHandler<CreateCustomerCommand, CommandResponse<Guid>>
{
    public async Task<CommandResponse<Guid>> Handle(CreateCustomerCommand cmd, CancellationToken ct)
    {
        if (await idempotency.ExistsAsync(cmd.IdempotencyKey, cmd.RequestPath, ct))
        {
            logger.LogInformation("Idempotent replay for key {Key}", cmd.IdempotencyKey);
            return new CommandResponse<Guid>(await idempotency.GetResultAsync<Guid>(cmd.IdempotencyKey, ct), IsReplay: true);
        }

        var customer = new Customer(Guid.NewGuid(), cmd.Name, new Email(cmd.Email));
        await customers.AddAsync(customer, ct);
        await idempotency.StoreAsync(cmd.IdempotencyKey, cmd.RequestPath, customer.Id, ct);
        await uow.SaveChangesAsync(ct);

        logger.LogInformation("Customer {CustomerId} created", customer.Id);
        return new CommandResponse<Guid>(customer.Id, IsReplay: false);
    }
}
