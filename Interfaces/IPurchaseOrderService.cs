using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.PurchaseOrder;

namespace StokTakibi.API.Interfaces;

public interface IPurchaseOrderService
    : IGenericService<PurchaseOrderDto, CreatePurchaseOrderDto, UpdatePurchaseOrderDto>
{
    Task<PagedResult<PurchaseOrderDto>> GetPurchaseOrdersAsync(PurchaseOrderQueryDto query);
}