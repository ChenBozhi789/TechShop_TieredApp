using TechShop.Domain.Entities;
using TechShop.Domain.Exceptions;

namespace TechShop.Domain.Services;

public static class OrderPlacement
{
    // Applies the ordering rules and changes the product's stock.
    public static void Place(Order order, Product product)
    {
        if (string.IsNullOrWhiteSpace(order.CustomerName))
            throw new DomainException("The customer name cannot be left blank.");

        product.ReduceStock(order.Quantity);
    }
}