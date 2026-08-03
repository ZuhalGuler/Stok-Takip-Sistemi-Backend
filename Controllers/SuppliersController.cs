using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.Supplier;
using StokTakibi.API.Interfaces;

namespace StokTakibi.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class SuppliersController : ControllerBase
{
    private readonly ISupplierService _supplierService;

    public SuppliersController(ISupplierService supplierService)
    {
        _supplierService = supplierService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<SupplierDto>>>> GetSuppliers(
        [FromQuery] SupplierQueryDto query)
    {
        var result = await _supplierService.GetSuppliersAsync(query);

        return Ok(new ApiResponse<PagedResult<SupplierDto>>
        {
            Success = true,
            Message = "Tedarikçiler başarıyla listelendi.",
            Data = result
        });
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<SupplierDto>>> GetSupplier(int id)
    {
        var supplier = await _supplierService.GetByIdAsync(id);

        if (supplier == null)
        {
            return NotFound(new ApiResponse<SupplierDto>
            {
                Success = false,
                Message = "Tedarikçi bulunamadı."
            });
        }

        return Ok(new ApiResponse<SupplierDto>
        {
            Success = true,
            Message = "Tedarikçi bulundu.",
            Data = supplier
        });
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<SupplierDto>>> CreateSupplier(
        CreateSupplierDto dto)
    {
        var supplier = await _supplierService.CreateAsync(dto);

        return CreatedAtAction(nameof(GetSupplier),
            new { id = supplier.Id },
            new ApiResponse<SupplierDto>
            {
                Success = true,
                Message = "Tedarikçi oluşturuldu.",
                Data = supplier
            });
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateSupplier(
        int id,
        UpdateSupplierDto dto)
    {
        var updated = await _supplierService.UpdateAsync(id, dto);

        if (!updated)
        {
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Tedarikçi bulunamadı."
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Tedarikçi güncellendi."
        });
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteSupplier(int id)
    {
        var deleted = await _supplierService.DeleteAsync(id);

        if (!deleted)
        {
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Tedarikçi bulunamadı."
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Tedarikçi silindi."
        });
    }
}