using Microsoft.Extensions.DependencyInjection;

namespace TechShop.Application
{
    public static class ServiceProviderExtension
    {
        // Registers everything the Application layer owns: AutoMapper and the services.
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddAutoMapper(typeof(MappingProfile));

            services.AddScoped<IBrandService, BrandService>();
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IOrderService, OrderService>();

            return services;
        }
    }
}
