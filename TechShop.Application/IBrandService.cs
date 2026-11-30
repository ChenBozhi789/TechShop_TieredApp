using Models;

namespace TechShop.Application
{
    public interface IBrandService
    {
        void Add(BrandModel brandModel);
        BrandModel Get(int id);
        List<BrandModel> GetAll();
    }
}