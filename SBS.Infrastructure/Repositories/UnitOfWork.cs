using Microsoft.Extensions.Logging;
using SBS.Domain.Common;
using SBS.Domain.Interfaces.Repositories;
using SBS.Domain.Outbox;
using SBS.Infrastructure.Persistence;
using System.Text.Json;

namespace SBS.Infrastructure.Repositories;

public class UnitOfWork(AppDbContext db, ILogger<UnitOfWork> logger) : IUnitOfWork
{
    public async Task SaveChangesAsync(CancellationToken ct = default)
    {
        var domainEvents = db.ChangeTracker
            .Entries<Entity>()
            .SelectMany(e => e.Entity.DomainEvents)
            .ToList();

        foreach (var evt in domainEvents)
        {
            logger.LogDebug("Queuing outbox message for {EventType}", evt.GetType().Name);
            db.OutboxMessages.Add(new OutboxMessage
            {
                Type = evt.GetType().AssemblyQualifiedName!,
                Payload = JsonSerializer.Serialize(evt, evt.GetType())
            });
        }

        foreach (var entity in db.ChangeTracker.Entries<Entity>())
            entity.Entity.ClearDomainEvents();

        await db.SaveChangesAsync(ct);
    }
}
