using System.Collections;
using TechShop.Domain.Entities;

namespace TechShop.Domain.Repositories
{
    public interface IProductRepository
    {
        void Add(Product instance);
        void Delete(int id);
        void Delete(Product instance);
        Product Get(int id);
        List<Product> GetAll();
        IEnumerable List();
        void Update(Product instance);
    }
}