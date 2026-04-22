using MediatR;
using SBS.Application.Interfaces;

namespace SBS.Application.Commands;

public record CreateCustomerCommand(
    Guid IdempotencyKey,
    string RequestPath,
    string Name,
    string Email) : IRequest<CommandResult<Guid>>;
