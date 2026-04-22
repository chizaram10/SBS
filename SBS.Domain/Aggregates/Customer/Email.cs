using System.Text.RegularExpressions;

namespace SBS.Domain.Aggregates.Customer;

public record Email
{
    public string Value { get; }

    public Email(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || !Regex.IsMatch(value, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            throw new ArgumentException("Invalid email address.");
        Value = value.ToLowerInvariant();
    }

    public override string ToString() => Value;
}
