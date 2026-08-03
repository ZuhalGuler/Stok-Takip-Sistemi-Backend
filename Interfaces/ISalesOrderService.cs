using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.SalesOrder;

namespace StokTakibi.API.Interfaces;

public interface ISalesOrderService
    : IGenericService<SalesOrderDto, CreateSalesOrderDto, UpdateSalesOrderDto>
{
    Task<PagedResult<SalesOrderDto>> GetSalesOrdersAsync(SalesOrderQueryDto query);
}