// namespace DataAccessLayer.Models
namespace TechShop.Domain.Repositories
{
    public interface IUnitOfWork
    {
        IBrandRepository BrandRepository { get; }
        IOrderRepository OrderRepository { get; }
        IProductRepository ProductRepository { get; }

        void Dispose();
        void Save();
    }
}