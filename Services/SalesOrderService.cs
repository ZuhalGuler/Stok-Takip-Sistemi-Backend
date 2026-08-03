using AutoMapper;
using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.SalesOrder;
using StokTakibi.API.Interfaces;
using StokTakibi.API.Models;

namespace StokTakibi.API.Services;

public class SalesOrderService
    : GenericService<sales_order,
                     SalesOrderDto,
                     CreateSalesOrderDto,
                     UpdateSalesOrderDto>,
      ISalesOrderService
{
    private readonly ISalesOrderRepository _salesOrderRepository;

    public SalesOrderService(
        ISalesOrderRepository repository,
        IMapper mapper)
        : base(repository, mapper)
    {
        _salesOrderRepository = repository;
    }

    public async Task<PagedResult<SalesOrderDto>> GetSalesOrdersAsync(SalesOrderQueryDto query)
    {
        return await _salesOrderRepository.GetSalesOrdersAsync(query);
    }
}
