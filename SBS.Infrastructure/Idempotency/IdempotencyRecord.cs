namespace SBS.Infrastructure.Idempotency;

public class IdempotencyRecord
{
    public Guid Key { get; set; }
    public string RequestPath { get; set; } = default!;
    public string ResultJson { get; set; } = default!;
    public DateTime CreatedAt { get; set; }
}
