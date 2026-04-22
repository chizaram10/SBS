using MediatR;
using SBS.Application.Responses;

namespace SBS.Application.Commands;

public record CreateCustomerCommand(
    Guid IdempotencyKey,
    string RequestPath,
    string Name,
    string Email) : IRequest<CommandResponse<Guid>>;
