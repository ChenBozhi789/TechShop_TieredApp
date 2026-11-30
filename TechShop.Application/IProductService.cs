using Models;

namespace TechShop.Application
{
    public interface IProductService
    {
        void AddDesktop(DesktopModel desktopModel);
        void AddLaptop(LaptopModel laptopModel);
        void DeleteProduct(ProductModel productModel);
        ProductModel Get(int productId);
        List<ProductModel> GetAll();
        void UpdateProduct(ProductModel productModel);
    }
}