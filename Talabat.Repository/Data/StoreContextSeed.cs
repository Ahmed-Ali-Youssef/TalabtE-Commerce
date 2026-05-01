using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Talabat.Core.Entities;

namespace Talabat.Repository.Data
{
    public static class StoreContextSeed
    {
        public async static Task SeedAsync(StoreContext dbContext)
        {
            if (!dbContext.Brands.Any())
            {
                var brandsData = File.ReadAllText("../Talabat.Repository/Data/DataSeed/brands.json");
                var brands = JsonSerializer.Deserialize<List<ProductBrand>>(brandsData);

                if (brands?.Count() > 0)
                {
                    foreach (var brand in brands)
                        dbContext.Set<ProductBrand>().Add(brand);
                    dbContext.SaveChanges();
                } 
            }
            if (dbContext.Categories.Count() == 0)
            {
                var categoriesData = File.ReadAllText("../Talabat.Repository/Data/DataSeed/categories.json");
                var categories = JsonSerializer.Deserialize<List<ProductCategory>>(categoriesData);

                if (categories?.Count() > 0)
                {
                    foreach (var category in categories)
                        dbContext.Set<ProductCategory>().Add(category);
                    dbContext.SaveChanges();
                }
            }
            if (dbContext.Products.Count() == 0)
            {
                var productssData = File.ReadAllText("../Talabat.Repository/Data/DataSeed/products.json");
                var products = JsonSerializer.Deserialize<List<Product>>(productssData);

                if (products?.Count() > 0)
                {
                    foreach (var product in products)
                        dbContext.Set<Product>().Add(product);
                    dbContext.SaveChanges();
                }
            }
        }
    }
}
