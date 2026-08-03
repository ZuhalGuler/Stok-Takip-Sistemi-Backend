using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.Warehouse;
using StokTakibi.API.Interfaces;

namespace StokTakibi.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class WarehousesController : ControllerBase
{
    private readonly IWarehouseService _warehouseService;

    public WarehousesController(IWarehouseService warehouseService)
    {
        _warehouseService = warehouseService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<WarehouseDto>>>> GetWarehouses(
        [FromQuery] WarehouseQueryDto query)
    {
        var result = await _warehouseService.GetWarehousesAsync(query);

        return Ok(new ApiResponse<PagedResult<WarehouseDto>>
        {
            Success = true,
            Message = "Depolar başarıyla listelendi.",
            Data = result
        });
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<WarehouseDto>>> GetWarehouse(int id)
    {
        var warehouse = await _warehouseService.GetByIdAsync(id);

        if (warehouse == null)
        {
            return NotFound(new ApiResponse<WarehouseDto>
            {
                Success = false,
                Message = "Depo bulunamadı."
            });
        }

        return Ok(new ApiResponse<WarehouseDto>
        {
            Success = true,
            Message = "Depo bulundu.",
            Data = warehouse
        });
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<WarehouseDto>>> CreateWarehouse(CreateWarehouseDto dto)
    {
        var warehouse = await _warehouseService.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetWarehouse),
            new { id = warehouse.Id },
            new ApiResponse<WarehouseDto>
            {
                Success = true,
                Message = "Depo başarıyla oluşturuldu.",
                Data = warehouse
            });
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateWarehouse(
        int id,
        UpdateWarehouseDto dto)
    {
        var updated = await _warehouseService.UpdateAsync(id, dto);

        if (!updated)
        {
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Depo bulunamadı."
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Depo başarıyla güncellendi."
        });
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteWarehouse(int id)
    {
        var deleted = await _warehouseService.DeleteAsync(id);

        if (!deleted)
        {
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Depo bulunamadı."
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Depo başarıyla silindi."
        });
    }
}