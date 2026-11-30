using TechShop.Domain.Exceptions;
using TechShop.Domain.ValueObjects;

namespace TechShop.Domain.Entities
{
    // Aggregate root. Its state can only be set through Create, so the
    // amount, status and time stamp are always decided by the domain,
    // never by the caller.
    public class Order
    {
        public const string PendingStatus = "Pending";

        public int OrderID { get; private set; }
        public int ProductID { get; private set; }
        public int Quantity { get; private set; }
        public decimal Amount { get; private set; }

        public CustomerContact Customer { get; private set; } = null!;

        public string OrderStatus { get; private set; } = PendingStatus;
        public DateTime TimeStamp { get; private set; }

        public Product? OrderedProduct { get; private set; }

        // Used by EF Core when loading orders.
        private Order() { }

        // Internal: outside the Domain, orders are placed through
        // OrderPlacement, which also reduces the product's stock.
        internal static Order Create(Product product, int quantity, CustomerContact customer)
        {
            if (quantity <= 0)
                throw new DomainException("Quantity must be at least 1.");

            return new Order
            {
                ProductID = product.ProductID,
                Quantity = quantity,
                Amount = product.Price * quantity,
                Customer = customer,
                OrderStatus = PendingStatus,
                TimeStamp = DateTime.Now
            };
        }
    }
}
