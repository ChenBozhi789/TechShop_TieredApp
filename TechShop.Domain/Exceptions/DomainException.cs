namespace TechShop.Domain.Exceptions;

// Thrown when a business rule is broken (e.g. "not enough stock").
public class DomainException : Exception
{
    public DomainException(string message) : base(message) { }
}