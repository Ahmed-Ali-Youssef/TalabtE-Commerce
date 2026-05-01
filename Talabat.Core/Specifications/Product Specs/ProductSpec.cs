using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core.Entities;
using Talabat.Core.Specifications.Product_Specs;

namespace Talabat.Core.Specifications
{
    public class ProductSpec:BaseSpecification<Product>
    {
        public ProductSpec(ProductSpecsParams productParams)
            :base(p=>
                 ( !productParams.BrandId.HasValue || p.BrandId == productParams.BrandId) &&
                 (!productParams.CategoryId.HasValue || p.CategoryId == productParams.CategoryId) 
                 )
        {
            Includes.Add(p => p.ProductBrand);
            Includes.Add(p => p.ProductCategory);

            if (!string.IsNullOrEmpty(productParams.Sort))
            {
                switch (productParams.Sort)
                {
                    case "PricAsce":
                        OrderByAsc = p => p.Price;
                        break;
                    case "PriceDesc":
                        OrderByDesc = p => p.Price;
                        break;
                }
            }
            else
                OrderByAsc = p=>p.Name;

            ApplyPagination(productParams.PageSize, productParams.PageIndex);
        }
        public ProductSpec(int id) : base(p=>p.Id==id)
        {
            Includes.Add(p => p.ProductBrand);
            Includes.Add(p => p.ProductCategory);
        }
    }
}
