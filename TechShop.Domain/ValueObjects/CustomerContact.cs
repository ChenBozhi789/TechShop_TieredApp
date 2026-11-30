using TechShop.Domain.Exceptions;

namespace TechShop.Domain.ValueObjects;

// Value object: who placed an order. It has no identity of its own, is
// immutable, and two contacts with the same values are equal (record).
// It is stored in the existing Orders columns (CustomerName, Email, Number).
public sealed record CustomerContact
{
    public string Name { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string Phone { get; private set; } = string.Empty;

    // Used by EF Core when loading existing rows, so old data never fails to load.
    private CustomerContact() { }

    private CustomerContact(string name, string email, string phone)
    {
        Name = name;
        Email = email;
        Phone = phone;
    }

    // The only way to create a new contact, so every new one is valid.
    public static CustomerContact Create(string? name, string? email, string? phone)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("The customer name cannot be left blank.");

        var trimmedEmail = email?.Trim() ?? string.Empty;
        var at = trimmedEmail.IndexOf('@');
        if (at <= 0 || at == trimmedEmail.Length - 1)
            throw new DomainException("A valid email address is required.");

        if (string.IsNullOrWhiteSpace(phone))
            throw new DomainException("A phone number is required.");

        return new CustomerContact(name.Trim(), trimmedEmail, phone.Trim());
    }
}
