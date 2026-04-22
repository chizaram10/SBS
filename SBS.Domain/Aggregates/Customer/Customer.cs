using SBS.Domain.Common;

namespace SBS.Domain.Aggregates.Customer;

public class Customer(Guid id, string name, Email email) : Entity(id)
{
    public string Name { get; private set; } = string.IsNullOrWhiteSpace(name)
        ? throw new ArgumentException("Name is required.")
        : name;

    public Email Email { get; private set; } = email;

    private Customer() : this(Guid.Empty, "placeholder", new Email("placeholder@placeholder.com")) { }
}
