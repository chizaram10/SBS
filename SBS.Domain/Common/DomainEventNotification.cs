using MediatR;
using SBS.Domain.Interfaces;

namespace SBS.Domain.Common;

public class DomainEventNotification<T>(T domainEvent) : INotification
    where T : IDomainEvent
{
    public T DomainEvent { get; } = domainEvent;
}
