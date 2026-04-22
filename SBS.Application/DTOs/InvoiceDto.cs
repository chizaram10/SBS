namespace SBS.Application.DTOs;

public record InvoiceDto(
    Guid Id,
    Guid SubscriptionId,
    decimal Amount,
    string Currency,
    string Status,
    DateTime DueDate,
    DateTime? PaidAt);
