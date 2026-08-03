using AutoMapper;
using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.ProductStock;
using StokTakibi.API.Interfaces;
using StokTakibi.API.Models;

namespace StokTakibi.API.Services;

public class ProductStockService
    : GenericService<product_stock,
                     ProductStockDto,
                     CreateProductStockDto,
                     UpdateProductStockDto>,
      IProductStockService
{
    private readonly IProductStockRepository _productStockRepository;

    public ProductStockService(
        IProductStockRepository productStockRepository,
        IMapper mapper)
        : base(productStockRepository, mapper)
    {
        _productStockRepository = productStockRepository;
    }

    public async Task<PagedResult<ProductStockDto>> GetProductStocksAsync(ProductStockQueryDto query)
    {
        return await _productStockRepository.GetProductStocksAsync(query);
    }
}