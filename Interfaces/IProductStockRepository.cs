using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.ProductStock;
using StokTakibi.API.Models;

namespace StokTakibi.API.Interfaces;

public interface IProductStockRepository
    : IGenericRepository<product_stock>
{
    Task<PagedResult<ProductStockDto>> GetProductStocksAsync(ProductStockQueryDto query);

    Task<List<product_stock>> GetAllWithDetailsAsync();

    Task<product_stock?> GetByIdWithDetailsAsync(int id);
}