using MediatR;
using SBS.API.Filters;
using SBS.Application.Commands;
using SBS.Application.Queries;

namespace SBS.API.Endpoints;

public static class InvoiceEndpoints
{
    public static void MapInvoiceEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/invoices").WithTags("Invoices");

        group.MapGet("/customer/{customerId:guid}", async (Guid customerId, IMediator mediator) =>
        {
            var invoices = await mediator.Send(new GetInvoicesByCustomerQuery(customerId));
            return Results.Ok(invoices);
        });

        group.MapPost("/{id:guid}/pay", async (Guid id, HttpContext ctx, IMediator mediator) =>
        {
            var key = (Guid)ctx.Items[IdempotencyHeader.ItemsKey]!;
            var path = (string)ctx.Items[IdempotencyHeader.PathItemsKey]!;
            await mediator.Send(new PayInvoiceCommand(key, path, id));
            return Results.NoContent();
        }).AddEndpointFilter<IdempotencyKeyFilter>()
          .WithMetadata(new RequiresIdempotencyKeyAttribute());
    }
}
