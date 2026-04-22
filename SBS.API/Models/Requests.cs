using SBS.Domain.Enums;

namespace SBS.API.Models;

public record CreateCustomerRequest(string Name, string Email);

public record CreateSubscriptionRequest(
    Guid CustomerId,
    PlanName PlanName,
    decimal Price,
    Currency Currency,
    BillingInterval Interval);
