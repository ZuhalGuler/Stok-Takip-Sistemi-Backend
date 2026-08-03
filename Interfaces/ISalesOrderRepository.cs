using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.SalesOrder;
using StokTakibi.API.Models;

namespace StokTakibi.API.Interfaces;

public interface ISalesOrderRepository : IGenericRepository<sales_order>
{
    Task<PagedResult<SalesOrderDto>> GetSalesOrdersAsync(SalesOrderQueryDto query);

    Task<List<sales_order>> GetAllWithDetailsAsync();

    Task<sales_order?> GetByIdWithDetailsAsync(int id);
}