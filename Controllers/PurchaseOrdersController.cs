using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.PurchaseOrder;
using StokTakibi.API.Interfaces;

namespace StokTakibi.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class PurchaseOrdersController : ControllerBase
{
    private readonly IPurchaseOrderService _purchaseOrderService;

    public PurchaseOrdersController(IPurchaseOrderService purchaseOrderService)
    {
        _purchaseOrderService = purchaseOrderService;
    }

    // GET: api/purchaseorders
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<PurchaseOrderDto>>>> GetPurchaseOrders(
        [FromQuery] PurchaseOrderQueryDto query)
    {
        var result = await _purchaseOrderService.GetPurchaseOrdersAsync(query);

        return Ok(new ApiResponse<PagedResult<PurchaseOrderDto>>
        {
            Success = true,
            Message = "Satın alma siparişleri başarıyla listelendi.",
            Data = result
        });
    }

    // GET: api/purchaseorders/5
    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<PurchaseOrderDto>>> GetPurchaseOrder(int id)
    {
        var order = await _purchaseOrderService.GetByIdAsync(id);

        if (order == null)
        {
            return NotFound(new ApiResponse<PurchaseOrderDto>
            {
                Success = false,
                Message = "Satın alma siparişi bulunamadı."
            });
        }

        return Ok(new ApiResponse<PurchaseOrderDto>
        {
            Success = true,
            Message = "Satın alma siparişi bulundu.",
            Data = order
        });
    }

    // POST: api/purchaseorders
    [HttpPost]
    public async Task<ActionResult<ApiResponse<PurchaseOrderDto>>> CreatePurchaseOrder(
        [FromBody] CreatePurchaseOrderDto dto)
    {
        var order = await _purchaseOrderService.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetPurchaseOrder),
            new { id = order.Id },
            new ApiResponse<PurchaseOrderDto>
            {
                Success = true,
                Message = "Satın alma siparişi başarıyla oluşturuldu.",
                Data = order
            });
    }

    // PUT: api/purchaseorders/5
    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<object>>> UpdatePurchaseOrder(
        int id,
        [FromBody] UpdatePurchaseOrderDto dto)
    {
        var updated = await _purchaseOrderService.UpdateAsync(id, dto);

        if (!updated)
        {
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Satın alma siparişi bulunamadı."
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Satın alma siparişi başarıyla güncellendi."
        });
    }

    // DELETE: api/purchaseorders/5
    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<object>>> DeletePurchaseOrder(int id)
    {
        var deleted = await _purchaseOrderService.DeleteAsync(id);

        if (!deleted)
        {
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Satın alma siparişi bulunamadı."
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Satın alma siparişi başarıyla silindi."
        });
    }
}