using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.Product;
using StokTakibi.API.Models;

namespace StokTakibi.API.Interfaces;

public interface IProductRepository : IGenericRepository<product>
{
    Task<PagedResult<ProductDto>> GetProductsAsync(ProductQueryDto query);
}