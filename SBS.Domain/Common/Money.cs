using SBS.Domain.Enums;

namespace SBS.Domain.Common;

public record Money
{
    public decimal Amount { get; init; }
    public Currency Currency { get; init; }

#pragma warning disable CS8618
    private Money() { }
#pragma warning restore CS8618

    public Money(decimal amount, Currency currency)
    {
        if (amount < 0) throw new ArgumentException("Amount cannot be negative.");
        Amount = amount;
        Currency = currency;
    }

    public static Money Zero(Currency currency = Currency.USD) => new(0, currency);
    public static Money Of(decimal amount, Currency currency = Currency.USD) => new(amount, currency);

    public Money Add(Money other)
    {
        if (Currency != other.Currency) throw new InvalidOperationException("Currency mismatch.");
        return this with { Amount = Amount + other.Amount };
    }
}
