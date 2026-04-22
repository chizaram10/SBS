using SBS.Domain.Aggregates.Customer;

namespace SBS.Tests.Domain;

public class CustomerTests
{
    [Fact]
    public void Create_WithValidData_SetsProperties()
    {
        var id = Guid.NewGuid();
        var customer = new Customer(id, "Alice Smith", new Email("Alice@Example.COM"));

        Assert.Equal(id, customer.Id);
        Assert.Equal("Alice Smith", customer.Name);
        Assert.Equal("alice@example.com", customer.Email.Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithBlankName_Throws(string name)
    {
        Assert.Throws<ArgumentException>(() =>
            new Customer(Guid.NewGuid(), name, new Email("alice@example.com")));
    }

    [Fact]
    public void Create_NoDomainEventsRaised()
    {
        var customer = new Customer(Guid.NewGuid(), "Alice", new Email("alice@example.com"));
        Assert.Empty(customer.DomainEvents);
    }
}
