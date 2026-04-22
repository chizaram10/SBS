using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SBS.Domain.Interfaces;
using SBS.Domain.Repositories;
using SBS.Infrastructure.BackgroundJobs;
using SBS.Infrastructure.Idempotency;
using SBS.Infrastructure.Persistence;
using SBS.Infrastructure.Repositories;

namespace SBS.Infrastructure;

public static class InfrastructureServiceRegistration
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddDbContext<AppDbContext>(opt =>
            opt.UseInMemoryDatabase("SBS"));

        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<ISubscriptionRepository, SubscriptionRepository>();
        services.AddScoped<IInvoiceRepository, InvoiceRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IIdempotencyService, IdempotencyService>();

        services.AddHostedService<BillingCycleJob>();
        services.AddHostedService<OutboxProcessorJob>();

        return services;
    }
}
