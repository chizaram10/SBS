using SBS.Domain.Aggregates.Subscription;

namespace SBS.API.Models;

public record CreateCustomerRequest(string Name, string Email);

public record CreateSubscriptionRequest(
    Guid CustomerId,
    string PlanName,
    decimal Price,
    string Currency,
    BillingInterval Interval);
