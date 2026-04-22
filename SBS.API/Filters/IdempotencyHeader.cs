namespace SBS.API.Filters;

[AttributeUsage(AttributeTargets.Method)]
public sealed class RequiresIdempotencyKeyAttribute : Attribute;

public static class IdempotencyHeader
{
    public const string HeaderName = "Idempotency-Key";
    public const string ItemsKey = "IdempotencyKey";
    public const string PathItemsKey = "IdempotencyPath";

    public static bool TryRead(HttpContext ctx, out Guid key)
    {
        key = Guid.Empty;
        var value = ctx.Request.Headers[HeaderName].FirstOrDefault();
        return value is not null && Guid.TryParse(value, out key);
    }

    public static IResult Missing() =>
        Results.BadRequest(new { error = $"'{HeaderName}' header is required and must be a valid GUID." });
}

public class IdempotencyKeyFilter : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext ctx, EndpointFilterDelegate next)
    {
        if (!IdempotencyHeader.TryRead(ctx.HttpContext, out var key))
            return IdempotencyHeader.Missing();

        ctx.HttpContext.Items[IdempotencyHeader.ItemsKey] = key;
        ctx.HttpContext.Items[IdempotencyHeader.PathItemsKey] = ctx.HttpContext.Request.Path.Value;
        return await next(ctx);
    }
}
