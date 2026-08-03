using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.ProductStock;
using StokTakibi.API.Interfaces;

namespace StokTakibi.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ProductStocksController : ControllerBase
{
    private readonly IProductStockService _productStockService;

    public ProductStocksController(IProductStockService productStockService)
    {
        _productStockService = productStockService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<ProductStockDto>>>> GetProductStocks(
        [FromQuery] ProductStockQueryDto query)
    {
        var result = await _productStockService.GetProductStocksAsync(query);

        return Ok(new ApiResponse<PagedResult<ProductStockDto>>
        {
            Success = true,
            Message = "Stok bilgileri başarıyla listelendi.",
            Data = result
        });
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<ProductStockDto>>> GetProductStock(int id)
    {
        var stock = await _productStockService.GetByIdAsync(id);

        if (stock == null)
        {
            return NotFound(new ApiResponse<ProductStockDto>
            {
                Success = false,
                Message = "Stok kaydı bulunamadı."
            });
        }

        return Ok(new ApiResponse<ProductStockDto>
        {
            Success = true,
            Message = "Stok kaydı bulundu.",
            Data = stock
        });
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<ProductStockDto>>> CreateProductStock(
        CreateProductStockDto dto)
    {
        var stock = await _productStockService.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetProductStock),
            new { id = stock.Id },
            new ApiResponse<ProductStockDto>
            {
                Success = true,
                Message = "Stok kaydı başarıyla oluşturuldu.",
                Data = stock
            });
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateProductStock(
        int id,
        UpdateProductStockDto dto)
    {
        var updated = await _productStockService.UpdateAsync(id, dto);

        if (!updated)
        {
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Stok kaydı bulunamadı."
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Stok kaydı başarıyla güncellendi."
        });
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteProductStock(int id)
    {
        var deleted = await _productStockService.DeleteAsync(id);

        if (!deleted)
        {
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Stok kaydı bulunamadı."
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Stok kaydı başarıyla silindi."
        });
    }
}