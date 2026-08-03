using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.SalesOrder;
using StokTakibi.API.Interfaces;

namespace StokTakibi.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class SalesOrdersController : ControllerBase
{
    private readonly ISalesOrderService _salesOrderService;

    public SalesOrdersController(ISalesOrderService salesOrderService)
    {
        _salesOrderService = salesOrderService;
    }

    // GET: api/salesorders
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<SalesOrderDto>>>> GetSalesOrders(
        [FromQuery] SalesOrderQueryDto query)
    {
        var result = await _salesOrderService.GetSalesOrdersAsync(query);

        return Ok(new ApiResponse<PagedResult<SalesOrderDto>>
        {
            Success = true,
            Message = "Satış siparişleri başarıyla listelendi.",
            Data = result
        });
    }

    // GET: api/salesorders/5
    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<SalesOrderDto>>> GetSalesOrder(int id)
    {
        var order = await _salesOrderService.GetByIdAsync(id);

        if (order == null)
        {
            return NotFound(new ApiResponse<SalesOrderDto>
            {
                Success = false,
                Message = "Satış siparişi bulunamadı."
            });
        }

        return Ok(new ApiResponse<SalesOrderDto>
        {
            Success = true,
            Message = "Satış siparişi bulundu.",
            Data = order
        });
    }

    // POST: api/salesorders
    [HttpPost]
    public async Task<ActionResult<ApiResponse<SalesOrderDto>>> CreateSalesOrder(
        [FromBody] CreateSalesOrderDto dto)
    {
        var order = await _salesOrderService.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetSalesOrder),
            new { id = order.Id },
            new ApiResponse<SalesOrderDto>
            {
                Success = true,
                Message = "Satış siparişi başarıyla oluşturuldu.",
                Data = order
            });
    }

    // PUT: api/salesorders/5
    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateSalesOrder(
        int id,
        [FromBody] UpdateSalesOrderDto dto)
    {
        var updated = await _salesOrderService.UpdateAsync(id, dto);

        if (!updated)
        {
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Satış siparişi bulunamadı."
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Satış siparişi başarıyla güncellendi."
        });
    }

    // DELETE: api/salesorders/5
    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteSalesOrder(int id)
    {
        var deleted = await _salesOrderService.DeleteAsync(id);

        if (!deleted)
        {
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Satış siparişi bulunamadı."
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Satış siparişi başarıyla silindi."
        });
    }
}