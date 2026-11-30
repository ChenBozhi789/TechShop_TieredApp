using AutoMapper;
using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechShop.Domain.Entities;

namespace TechShop.Application
{
    public class MappingProfile : Profile
    {
        // Mapping configuration file
        public MappingProfile()
        {
            CreateMap<Brand, BrandModel>()
                .ForMember(dest => dest.Products, opt => opt.Ignore());
            CreateMap<BrandModel, Brand>()
                .ForMember(dest => dest.Products, opt => opt.Ignore());

            // Orders are never created through a product DTO; only OrderPlacement creates them.
            CreateMap<Product, ProductModel>();
            CreateMap<ProductModel, Product>()
                .ForMember(dest => dest.Orders, opt => opt.Ignore());

            CreateMap<Laptop, LaptopModel>()
                .ForMember(dest => dest.Orders, opt => opt.Ignore());
            CreateMap<LaptopModel, Laptop>()
                .ForMember(dest => dest.Orders, opt => opt.Ignore());

            CreateMap<Desktop, DesktopModel>();
            CreateMap<DesktopModel, Desktop>()
                .ForMember(dest => dest.Orders, opt => opt.Ignore());

            // One way only: an Order aggregate is read into a DTO, never built from one.
            CreateMap<Order, OrderModel>()
                .ForMember(dest => dest.CustomerName, opt => opt.MapFrom(src => src.Customer.Name))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Customer.Email))
                .ForMember(dest => dest.Number, opt => opt.MapFrom(src => src.Customer.Phone));
        }
    }
}
