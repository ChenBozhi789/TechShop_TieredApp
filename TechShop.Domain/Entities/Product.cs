using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechShop.Domain.Exceptions;

namespace TechShop.Domain.Entities

{
    public abstract class Product
    {
        public int ProductID { get; set; }
        public int BrandID { get; set; } // Foreign key
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string ProductImage { get; set; } = string.Empty;
        public DateTime PublishedDate { get; set; }
        public int StockQuantity { get; set; }
        public string ProductType { get; set; } = string.Empty;
        public DateTime LastModifiedDate { get; set; }

        public string CPU { get; set; } = string.Empty;
        public string GPU { get; set; } = string.Empty;
        public string Memory { get; set; } = string.Empty;

        public Brand? Brand { get; set; } // ?
        public ICollection<Order>? Orders { get; set; } // Navigation property

        public void ReduceStock(int quantity)
        {
            if (quantity <= 0)
                throw new DomainException("Quantity must be at least 1.");
            
            if (StockQuantity < quantity) 
                throw new DomainException("Not enough stock available.");
            
            StockQuantity -= quantity;
        }
    }

}
