using Models;
using TechShop.Domain.Repositories;
using TechShop.Domain.Services;
using TechShop.Domain.ValueObjects;

namespace TechShop.Application
{
    public class OrderService : IOrderService
    {
        protected IUnitOfWork UnitOfWork { get; private set; }

        public OrderService(IUnitOfWork unitOfWork)
        {
            UnitOfWork = unitOfWork;
        }

        // Use case: place an order. The Application layer only loads, delegates
        // to the Domain and saves. The DTO's Amount, OrderStatus and TimeStamp are
        // ignored: the Order aggregate decides them.
        public int Add(OrderModel orderModel)
        {
            var product = UnitOfWork.ProductRepository.Get(orderModel.ProductID)
                          ?? throw new InvalidOperationException("Product not found");

            var customer = CustomerContact.Create(orderModel.CustomerName, orderModel.Email, orderModel.Number);
            var order = OrderPlacement.Place(product, orderModel.Quantity, customer);

            UnitOfWork.OrderRepository.Add(order);
            UnitOfWork.Save(); // order and new stock are saved together

            return order.OrderID;
        }
    }
}
