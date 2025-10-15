using Abp.Application.Services;
using Abp.Domain.Repositories;
using MTProject.Entities;
using MTProject.Products.Dto;

namespace MTProject.Products
{
    // Kế thừa AsyncCrudAppService để có CRUD tự động
    public class ProductAppService : AsyncCrudAppService<Product, ProductDto, int>
    {
        public ProductAppService(IRepository<Product, int> repository)
            : base(repository)
        {
        }
    }
}
