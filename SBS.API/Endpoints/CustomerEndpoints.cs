using MediatR;
using SBS.API.Filters;
using SBS.API.Models;
using SBS.Application.Commands;
using SBS.Application.Queries;

namespace SBS.API.Endpoints;

public static class CustomerEndpoints
{
    public static void MapCustomerEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/customers").WithTags("Customers");

        group.MapGet("/", async (IMediator mediator) =>
        {
            var customers = await mediator.Send(new GetAllCustomersQuery());
            return Results.Ok(customers);
        });

        group.MapGet("/{id:guid}", async (Guid id, IMediator mediator) =>
        {
            var customer = await mediator.Send(new GetCustomerByIdQuery(id));
            return customer is null ? Results.NotFound() : Results.Ok(customer);
        });

        group.MapPost("/", async (CreateCustomerRequest req, HttpContext ctx, IMediator mediator) =>
        {
            var key = (Guid)ctx.Items[IdempotencyHeader.ItemsKey]!;
            var path = (string)ctx.Items[IdempotencyHeader.PathItemsKey]!;
            var result = await mediator.Send(new CreateCustomerCommand(key, path, req.Name, req.Email));
            return result.IsReplay
                ? Results.Ok(new { id = result.Value })
                : Results.Created($"/customers/{result.Value}", new { id = result.Value });
        }).AddEndpointFilter<IdempotencyKeyFilter>()
          .WithMetadata(new RequiresIdempotencyKeyAttribute());
    }
}
