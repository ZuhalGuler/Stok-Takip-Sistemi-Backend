using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.Product;
using StokTakibi.API.Interfaces;

namespace StokTakibi.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    // GET: api/products
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<ProductDto>>>> GetProducts(
        [FromQuery] ProductQueryDto query)
    {
        var result = await _productService.GetProductsAsync(query);

        return Ok(new ApiResponse<PagedResult<ProductDto>>
        {
            Success = true,
            Message = "Ürünler başarıyla listelendi.",
            Data = result
        });
    }

    // GET: api/products/5
    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<ProductDto>>> GetProduct(int id)
    {
        var product = await _productService.GetByIdAsync(id);

        if (product == null)
        {
            return NotFound(new ApiResponse<ProductDto>
            {
                Success = false,
                Message = "Ürün bulunamadı."
            });
        }

        return Ok(new ApiResponse<ProductDto>
        {
            Success = true,
            Message = "Ürün bulundu.",
            Data = product
        });
    }

    // POST: api/products
    [HttpPost]
    public async Task<ActionResult<ApiResponse<ProductDto>>> CreateProduct(
        CreateProductDto dto)
    {
        var product = await _productService.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetProduct),
            new { id = product.Id },
            new ApiResponse<ProductDto>
            {
                Success = true,
                Message = "Ürün başarıyla oluşturuldu.",
                Data = product
            });
    }

    // PUT: api/products/5
    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateProduct(
        int id,
        UpdateProductDto dto)
    {
        var updated = await _productService.UpdateAsync(id, dto);

        if (!updated)
        {
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Ürün bulunamadı."
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Ürün başarıyla güncellendi."
        });
    }

    // DELETE: api/products/5
    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteProduct(int id)
    {
        var deleted = await _productService.DeleteAsync(id);

        if (!deleted)
        {
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Ürün bulunamadı."
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Ürün başarıyla silindi."
        });
    }
}