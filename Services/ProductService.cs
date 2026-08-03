using AutoMapper;
using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.Product;
using StokTakibi.API.Interfaces;
using StokTakibi.API.Models;

namespace StokTakibi.API.Services;

public class ProductService
    : GenericService<product, ProductDto, CreateProductDto, UpdateProductDto>,
      IProductService
{
    private readonly IProductRepository _productRepository;

    public ProductService(
        IProductRepository repository,
        IMapper mapper)
        : base(repository, mapper)
    {
        _productRepository = repository;
    }

    public async Task<PagedResult<ProductDto>> GetProductsAsync(ProductQueryDto query)
    {
        return await _productRepository.GetProductsAsync(query);
    }
}