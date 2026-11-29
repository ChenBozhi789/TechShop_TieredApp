using System.Collections;
using TechShop.Domain.Entities;

// namespace DataAccessLayer.Models
namespace TechShop.Domain.Repositories
{
    public interface IBrandRepository
    {
        void Add(Brand instance);
        Brand Get(int id);
        List<Brand> GetAll();
        void Update(Brand instance);
        void Delete(Brand instance);
        void Delete(int id);        
        IEnumerable List();        
    }
}