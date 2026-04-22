using SBS.Domain.Common;

namespace SBS.Tests.Domain;

public class MoneyTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(0.01)]
    [InlineData(100)]
    [InlineData(99999.99)]
    public void Of_WithValidAmount_Succeeds(decimal amount)
    {
        var money = Money.Of(amount);
        Assert.Equal(amount, money.Amount);
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(-100)]
    public void Of_WithNegativeAmount_Throws(decimal amount)
    {
        Assert.Throws<ArgumentException>(() => Money.Of(amount));
    }

    [Fact]
    public void Of_DefaultCurrency_IsUSD()
    {
        var money = Money.Of(10);
        Assert.Equal("USD", money.Currency);
    }

    [Fact]
    public void Zero_ReturnsZeroAmount()
    {
        var money = Money.Zero();
        Assert.Equal(0, money.Amount);
        Assert.Equal("USD", money.Currency);
    }

    [Fact]
    public void Zero_WithCurrency_UsesGivenCurrency()
    {
        var money = Money.Zero("EUR");
        Assert.Equal("EUR", money.Currency);
    }

    [Fact]
    public void Add_SameCurrency_ReturnsSummedAmount()
    {
        var result = Money.Of(10.50m, "USD").Add(Money.Of(4.50m, "USD"));
        Assert.Equal(15m, result.Amount);
        Assert.Equal("USD", result.Currency);
    }

    [Fact]
    public void Add_DifferentCurrency_Throws()
    {
        var ex = Assert.Throws<InvalidOperationException>(() =>
            Money.Of(10, "USD").Add(Money.Of(5, "EUR")));
        Assert.Contains("currency", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Add_ToZero_ReturnsSameAmount()
    {
        var result = Money.Zero().Add(Money.Of(42m));
        Assert.Equal(42m, result.Amount);
    }

    [Fact]
    public void Equality_SameAmountAndCurrency_AreEqual()
    {
        Assert.Equal(Money.Of(10, "USD"), Money.Of(10, "USD"));
    }

    [Fact]
    public void Equality_DifferentAmount_AreNotEqual()
    {
        Assert.NotEqual(Money.Of(10, "USD"), Money.Of(20, "USD"));
    }

    [Fact]
    public void Equality_DifferentCurrency_AreNotEqual()
    {
        Assert.NotEqual(Money.Of(10, "USD"), Money.Of(10, "EUR"));
    }
}
