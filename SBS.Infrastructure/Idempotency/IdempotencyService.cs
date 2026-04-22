using Microsoft.EntityFrameworkCore;
using SBS.Domain.Interfaces.Services;
using SBS.Infrastructure.Persistence;
using System.Text.Json;

namespace SBS.Infrastructure.Idempotency;

public class IdempotencyService(AppDbContext db) : IIdempotencyService
{
    public async Task<bool> ExistsAsync(Guid key, CancellationToken ct = default) =>
        await db.IdempotencyRecords.AnyAsync(r => r.Key == key, ct);

    public async Task<T> GetResultAsync<T>(Guid key, CancellationToken ct = default)
    {
        var record = await db.IdempotencyRecords.FirstAsync(r => r.Key == key, ct);
        return JsonSerializer.Deserialize<T>(record.ResultJson)!;
    }

    public Task StoreAsync<T>(Guid key, T result, CancellationToken ct = default)
    {
        db.IdempotencyRecords.Add(new IdempotencyRecord
        {
            Key = key,
            ResultJson = JsonSerializer.Serialize(result),
            CreatedAt = DateTime.UtcNow
        });
        return Task.CompletedTask;
    }
}
