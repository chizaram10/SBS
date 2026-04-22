using MediatR;
using SBS.API.Filters;
using SBS.API.Models;
using SBS.Application.Commands;

namespace SBS.API.Endpoints;

public static class SubscriptionEndpoints
{
    public static void MapSubscriptionEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/subscriptions").WithTags("Subscriptions");

        group.MapPost("/", async (CreateSubscriptionRequest req, HttpContext ctx, IMediator mediator) =>
        {
            var key = (Guid)ctx.Items[IdempotencyHeader.ItemsKey]!;
            var result = await mediator.Send(new CreateSubscriptionCommand(
                key, req.CustomerId, req.PlanName, req.Price, req.Currency, req.Interval));
            return result.IsReplay
                ? Results.Ok(new { id = result.Value })
                : Results.Created($"/subscriptions/{result.Value}", new { id = result.Value });
        }).AddEndpointFilter<IdempotencyKeyFilter>()
        .WithMetadata(new RequiresIdempotencyKeyAttribute());

        group.MapDelete("/{id:guid}", async (Guid id, IMediator mediator) =>
        {
            await mediator.Send(new CancelSubscriptionCommand(id));
            return Results.NoContent();
        });
    }
}
