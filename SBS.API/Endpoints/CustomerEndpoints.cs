using MediatR;
using SBS.API.Filters;
using SBS.API.Models;
using SBS.Application.Commands;

namespace SBS.API.Endpoints;

public static class CustomerEndpoints
{
    public static void MapCustomerEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/customers").WithTags("Customers");

        group.MapPost("/", async (CreateCustomerRequest req, HttpContext ctx, IMediator mediator) =>
        {
            var key = (Guid)ctx.Items[IdempotencyHeader.ItemsKey]!;
            var result = await mediator.Send(new CreateCustomerCommand(key, req.Name, req.Email));
            return result.IsReplay
                ? Results.Ok(new { id = result.Value })
                : Results.Created($"/customers/{result.Value}", new { id = result.Value });
        }).AddEndpointFilter<IdempotencyKeyFilter>()
          .WithMetadata(new RequiresIdempotencyKeyAttribute());
    }
}
