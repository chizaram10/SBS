namespace SBS.Domain.Interfaces.Services;

public interface IIdempotencyService
{
    Task<bool> ExistsAsync(Guid key, string requestPath, CancellationToken ct = default);
    Task<T> GetResultAsync<T>(Guid key, CancellationToken ct = default);
    Task StoreAsync<T>(Guid key, string requestPath, T result, CancellationToken ct = default);
}
