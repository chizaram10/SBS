using SBS.Domain.Aggregates.Customer;

namespace SBS.Tests.Domain;

public class EmailTests
{
    [Theory]
    [InlineData("alice@example.com")]
    [InlineData("user+tag@domain.co.uk")]
    [InlineData("test.user@sub.domain.com")]
    public void Create_WithValidEmail_Succeeds(string value)
    {
        var email = new Email(value);
        Assert.Equal(value.ToLowerInvariant(), email.Value);
    }

    [Theory]
    [InlineData("notanemail")]
    [InlineData("missing@")]
    [InlineData("@nodomain.com")]
    [InlineData("no-at-sign.com")]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("spaces in@email.com")]
    public void Create_WithInvalidEmail_Throws(string value)
    {
        Assert.Throws<ArgumentException>(() => new Email(value));
    }

    [Fact]
    public void Create_NormalizesToLowercase()
    {
        var email = new Email("Alice@Example.COM");
        Assert.Equal("alice@example.com", email.Value);
    }

    [Fact]
    public void ToString_ReturnsValue()
    {
        var email = new Email("test@example.com");
        Assert.Equal("test@example.com", email.ToString());
    }

    [Fact]
    public void Equality_SameValue_AreEqual()
    {
        var email1 = new Email("test@example.com");
        var email2 = new Email("TEST@EXAMPLE.COM");
        Assert.Equal(email1, email2);
    }
}
