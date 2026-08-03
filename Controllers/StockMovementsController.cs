using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.StockMovement;
using StokTakibi.API.Interfaces;

namespace StokTakibi.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class StockMovementsController : ControllerBase
{
    private readonly IStockMovementService _service;

    public StockMovementsController(
        IStockMovementService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<StockMovementDto>>>> GetStockMovements(
        [FromQuery] StockMovementQueryDto query)
    {
        var result = await _service.GetStockMovementsAsync(query);

        return Ok(new ApiResponse<PagedResult<StockMovementDto>>
        {
            Success = true,
            Message = "Stok hareketleri başarıyla listelendi.",
            Data = result
        });
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<StockMovementDto>>> GetStockMovement(int id)
    {
        var movement = await _service.GetByIdAsync(id);

        if (movement == null)
        {
            return NotFound(new ApiResponse<StockMovementDto>
            {
                Success = false,
                Message = "Stok hareketi bulunamadı."
            });
        }

        return Ok(new ApiResponse<StockMovementDto>
        {
            Success = true,
            Message = "Stok hareketi bulundu.",
            Data = movement
        });
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<StockMovementDto>>> CreateStockMovement(CreateStockMovementDto dto)
    {
        var movement = await _service.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetStockMovement),
            new { id = movement.Id },
            new ApiResponse<StockMovementDto>
            {
                Success = true,
                Message = "Stok hareketi başarıyla kaydedildi.",
                Data = movement
            });
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateStockMovement(
        int id,
        UpdateStockMovementDto dto)
    {
        var updated = await _service.UpdateAsync(id, dto);

        if (!updated)
        {
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Stok hareketi bulunamadı."
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Stok hareketi başarıyla güncellendi."
        });
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteStockMovement(int id)
    {
        var deleted = await _service.DeleteAsync(id);

        if (!deleted)
        {
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Stok hareketi bulunamadı."
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Stok hareketi başarıyla silindi."
        });
    }
}