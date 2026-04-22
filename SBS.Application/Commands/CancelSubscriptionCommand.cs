using MediatR;

namespace SBS.Application.Commands;

public record CancelSubscriptionCommand(Guid SubscriptionId) : IRequest;
