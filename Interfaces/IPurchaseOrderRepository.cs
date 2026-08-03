using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.PurchaseOrder;
using StokTakibi.API.Models;

namespace StokTakibi.API.Interfaces;

public interface IPurchaseOrderRepository : IGenericRepository<purchase_order>
{
    Task<PagedResult<PurchaseOrderDto>> GetPurchaseOrdersAsync(PurchaseOrderQueryDto query);

    Task<List<purchase_order>> GetAllWithDetailsAsync();

    Task<purchase_order?> GetByIdWithDetailsAsync(int id);
}