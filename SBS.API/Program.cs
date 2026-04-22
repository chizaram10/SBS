using SBS.API.Endpoints;
using SBS.API.Filters;
using SBS.Application;
using SBS.Infrastructure;
using SBS.Infrastructure.Logging;
using System.Text.Json.Serialization;

namespace SBS.API;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.AddSerilog();

        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(c =>
        {
            c.OperationFilter<IdempotencyHeaderOperationFilter>();
            c.UseInlineDefinitionsForEnums();
        });
        builder.Services.ConfigureHttpJsonOptions(o =>
            o.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
        builder.Services.Configure<Microsoft.AspNetCore.Mvc.JsonOptions>(o =>
            o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
        builder.Services.AddApplication();
        builder.Services.AddInfrastructure();

        var app = builder.Build();

        try
        {
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.None);
            });

            app.UseExceptionHandler(err => err.Run(async ctx =>
            {
                var ex = ctx.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>()?.Error;
                ctx.Response.StatusCode = ex is InvalidOperationException or ArgumentException ? 400 : 500;
                await ctx.Response.WriteAsJsonAsync(new { error = ex?.Message });
            }));

            app.MapCustomerEndpoints();
            app.MapSubscriptionEndpoints();
            app.MapInvoiceEndpoints();

            app.Run();
        }
        catch (Exception ex)
        {
            var logger = app.Services.GetRequiredService<ILogger<Program>>();
            logger.LogCritical(ex, "Application startup failed");
            throw;
        }
    }
}
