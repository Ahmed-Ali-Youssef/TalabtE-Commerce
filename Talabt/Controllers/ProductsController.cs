using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Talabat.Core.Entities;
using Talabat.Core.Repositories.Contract;
using Talabat.Core.Specifications;
using Talabat.APIs.DTOs;
using Talabat.Core.Specifications.Product_Specs;
using Talabat.APIs.Helpers;
using System.Linq.Expressions;

namespace Talabat.APIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        public ProductsController(IGenericRepository<ProductBrand> brandsRepo, IGenericRepository<ProductCategory> categoriesRepo, IGenericRepository<Product> productRepo, IMapper mapper)
        {
            _brandsRepo = brandsRepo;
            _categoriesRepo = categoriesRepo;
            _productRepo = productRepo;
            _mapper = mapper;
        }

        private IGenericRepository<ProductBrand> _brandsRepo { get; }
        private IGenericRepository<ProductCategory> _categoriesRepo { get; }
        private IGenericRepository<Product> _productRepo { get; }
        private IMapper _mapper { get; }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductToReturnDTO>> GetProduct(int id)
       {
            var spec = new ProductSpec(id);
            var product = await _productRepo.GetWithSpecAsync(spec);

            if (product == null)
                return NotFound();

            return Ok(_mapper.Map<Product,ProductToReturnDTO>(product));
        }
        [HttpGet]
        public async Task<ActionResult<Pagination<ProductToReturnDTO>>> GetProducts([FromQuery]ProductSpecsParams productParams)
        {
            var spec = new ProductSpec(productParams);

            var products = await _productRepo.GetAllWithSpecAsync(spec);

            var data = _mapper.Map<IReadOnlyList<Product>, IReadOnlyList<ProductToReturnDTO>>(products);

            var paginationModel = new Pagination<ProductToReturnDTO>(data.Count , productParams.PageIndex , productParams.PageSize , data);

           return Ok(paginationModel);
        }
        [HttpGet("brands")]
        public async Task<ActionResult<IReadOnlyList<ProductBrand>>> GetBrands()
        {
            var brands = await _brandsRepo.GetAllAsync();
            return Ok(brands);
        }
        [HttpGet("categories")]
        public async Task<ActionResult<IReadOnlyList<ProductCategory>>> GetCategories()
        {
            var categories = await _categoriesRepo.GetAllAsync();
            return Ok(categories);
        }
    }
}
