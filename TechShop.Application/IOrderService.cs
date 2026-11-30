using Models;

namespace TechShop.Application
{
    public interface IOrderService
    {
        // Order Add(OrderModel orderModel);
        int Add(OrderModel orderModel);
    }
}