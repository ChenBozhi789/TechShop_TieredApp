using TechShop.Domain.Exceptions;
namespace TechShop.Domain.Services;

public static class ProductPolicy
{
    public static void EnsureValidName(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("The product name cannot be left blank.");
        }
    }
}