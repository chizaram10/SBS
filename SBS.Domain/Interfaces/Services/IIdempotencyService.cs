namespace SBS.Domain.Interfaces.Services;

public interface IIdempotencyService
{
    Task<bool> ExistsAsync(Guid key, CancellationToken ct = default);
    Task<T> GetResultAsync<T>(Guid key, CancellationToken ct = default);
    Task StoreAsync<T>(Guid key, T result, CancellationToken ct = default);
}
