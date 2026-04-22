using MediatR;
using SBS.Application.DTOs;

namespace SBS.Application.Queries;

public record GetSubscriptionByIdQuery(Guid SubscriptionId) : IRequest<SubscriptionDto?>;
