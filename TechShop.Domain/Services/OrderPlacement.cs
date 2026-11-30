using TechShop.Domain.Entities;
using TechShop.Domain.ValueObjects;

namespace TechShop.Domain.Services;

// Domain service: placing an order changes two aggregates (a new Order and
// the Product's stock), so the rule lives here rather than in either one.
public static class OrderPlacement
{
    public static Order Place(Product product, int quantity, CustomerContact customer)
    {
        var order = Order.Create(product, quantity, customer);
        product.ReduceStock(quantity);
        return order;
    }
}
