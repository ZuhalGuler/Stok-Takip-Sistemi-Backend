using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.ProductStock;

namespace StokTakibi.API.Interfaces;

public interface IProductStockService
    : IGenericService<ProductStockDto, CreateProductStockDto, UpdateProductStockDto>
{
    Task<PagedResult<ProductStockDto>> GetProductStocksAsync(ProductStockQueryDto query);
}