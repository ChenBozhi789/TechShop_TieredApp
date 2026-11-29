using System.Collections;
using TechShop.Domain.Entities; 
    
namespace TechShop.Domain.Repositories
{
    public interface IOrderRepository
    {
        void Add(Order instance);
        void Delete(int id);
        void Delete(Order instance);
        Order Get(int id);
        IEnumerable List();
        void Update(Order instance);
    }
}