using MediatR;
using SBS.Application.Interfaces;

namespace SBS.Application.Commands;

public record CreateCustomerCommand(
    Guid IdempotencyKey,
    string Name,
    string Email) : IRequest<CommandResult<Guid>>;
