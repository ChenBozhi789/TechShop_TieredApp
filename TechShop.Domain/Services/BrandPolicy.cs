using TechShop.Domain.Exceptions;

namespace TechShop.Domain.Services;

public static class BrandPolicy
{
    public static void EnsureValidName(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("The brand name cannot be empty.");
        }
    }
}