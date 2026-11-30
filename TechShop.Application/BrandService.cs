using AutoMapper;
using TechShop.Domain.Entities;
using TechShop.Domain.Repositories;
using TechShop.Domain.Services;
using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TechShop.Application
{
    public class BrandService : IBrandService
    {
        private readonly IMapper _mapper;
        protected IUnitOfWork UnitOfWork { get; private set; }

        public BrandService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            UnitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public List<BrandModel> GetAll()
        {
            var brands = UnitOfWork.BrandRepository.GetAll();
            return _mapper.Map<List<BrandModel>>(brands);
        }

        public BrandModel Get(int id)
        {
            var brand = UnitOfWork.BrandRepository.Get(id);
            return _mapper.Map<BrandModel>(brand);
        }

        public void Add(BrandModel brandModel)
        {
            BrandPolicy.EnsureValidName(brandModel.Name);

            var brandEntity = _mapper.Map<Brand>(brandModel);

            UnitOfWork.BrandRepository.Add(brandEntity);
            UnitOfWork.Save();
        }
    }
}