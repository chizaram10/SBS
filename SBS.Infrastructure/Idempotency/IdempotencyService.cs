using Microsoft.EntityFrameworkCore;
using SBS.Domain.Interfaces.Services;
using SBS.Infrastructure.Persistence;
using System.Text.Json;

namespace SBS.Infrastructure.Idempotency;

public class IdempotencyService(AppDbContext db) : IIdempotencyService
{
    public async Task<bool> ExistsAsync(Guid key, string requestPath, CancellationToken ct = default)
    {
        var record = await db.IdempotencyRecords.FirstOrDefaultAsync(r => r.Key == key, ct);
        if (record is null) return false;
        if (record.RequestPath != requestPath)
            throw new InvalidOperationException(
                $"Idempotency key '{key}' was already used for '{record.RequestPath}'.");
        return true;
    }

    public async Task<T> GetResultAsync<T>(Guid key, CancellationToken ct = default)
    {
        var record = await db.IdempotencyRecords.FirstAsync(r => r.Key == key, ct);
        return JsonSerializer.Deserialize<T>(record.ResultJson)!;
    }

    public Task StoreAsync<T>(Guid key, string requestPath, T result, CancellationToken ct = default)
    {
        db.IdempotencyRecords.Add(new IdempotencyRecord
        {
            Key = key,
            RequestPath = requestPath,
            ResultJson = JsonSerializer.Serialize(result),
            CreatedAt = DateTime.UtcNow
        });
        return Task.CompletedTask;
    }
}
