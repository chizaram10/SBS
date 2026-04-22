using SBS.Domain.Aggregates.Invoice;
using SBS.Domain.Common;
using SBS.Domain.Events;

namespace SBS.Tests.Domain;

public class InvoiceTests
{
    [Fact]
    public void Create_SetsPropertiesCorrectly()
    {
        var id = Guid.NewGuid();
        var subscriptionId = Guid.NewGuid();
        var customerId = Guid.NewGuid();
        var amount = Money.Of(29.99m, SBS.Domain.Enums.Currency.USD);
        var dueDate = new DateTime(2024, 2, 1, 0, 0, 0, DateTimeKind.Utc);

        var invoice = Invoice.Create(id, subscriptionId, customerId, amount, dueDate);

        Assert.Equal(id, invoice.Id);
        Assert.Equal(subscriptionId, invoice.SubscriptionId);
        Assert.Equal(customerId, invoice.CustomerId);
        Assert.Equal(amount, invoice.Amount);
        Assert.Equal(InvoiceStatus.Pending, invoice.Status);
        Assert.Equal(dueDate, invoice.DueDate);
        Assert.Null(invoice.PaidAt);
    }

    [Fact]
    public void Create_NoDomainEventsRaised()
    {
        var invoice = CreatePendingInvoice();
        Assert.Empty(invoice.DomainEvents);
    }

    [Fact]
    public void Pay_SetsStatusToPaid()
    {
        var invoice = CreatePendingInvoice();
        var paymentTime = DateTime.UtcNow;

        invoice.Pay(paymentTime);

        Assert.Equal(InvoiceStatus.Paid, invoice.Status);
        Assert.Equal(paymentTime, invoice.PaidAt);
    }

    [Fact]
    public void Pay_RaisesPaymentReceivedEvent()
    {
        var invoice = CreatePendingInvoice();
        var paymentTime = DateTime.UtcNow;

        invoice.Pay(paymentTime);

        Assert.Single(invoice.DomainEvents);
        var evt = Assert.IsType<PaymentReceived>(invoice.DomainEvents[0]);
        Assert.Equal(invoice.Id, evt.InvoiceId);
        Assert.Equal(invoice.SubscriptionId, evt.SubscriptionId);
        Assert.Equal(invoice.CustomerId, evt.CustomerId);
        Assert.Equal(invoice.Amount, evt.Amount);
        Assert.Equal(paymentTime, evt.PaidAt);
    }

    [Fact]
    public void Pay_AlreadyPaid_Throws()
    {
        var invoice = CreatePendingInvoice();
        invoice.Pay(DateTime.UtcNow);

        var ex = Assert.Throws<InvalidOperationException>(() => invoice.Pay(DateTime.UtcNow));
        Assert.Contains("already been paid", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Pay_AlreadyPaid_DoesNotRaiseSecondEvent()
    {
        var invoice = CreatePendingInvoice();
        invoice.Pay(DateTime.UtcNow);
        invoice.ClearDomainEvents();

        try { invoice.Pay(DateTime.UtcNow); } catch { }

        Assert.Empty(invoice.DomainEvents);
    }

    [Theory]
    [InlineData(0.01)]
    [InlineData(100)]
    [InlineData(9999.99)]
    public void Create_WithVariousAmounts_Succeeds(decimal amount)
    {
        var invoice = Invoice.Create(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(),
            Money.Of(amount), DateTime.UtcNow);

        Assert.Equal(amount, invoice.Amount.Amount);
    }

    private static Invoice CreatePendingInvoice() =>
        Invoice.Create(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(),
            Money.Of(29.99m), DateTime.UtcNow);
}
