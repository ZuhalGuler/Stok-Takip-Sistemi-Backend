using AutoMapper;
using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.PurchaseOrder;
using StokTakibi.API.Interfaces;
using StokTakibi.API.Models;

namespace StokTakibi.API.Services;

public class PurchaseOrderService
    : GenericService<purchase_order,
                     PurchaseOrderDto,
                     CreatePurchaseOrderDto,
                     UpdatePurchaseOrderDto>,
      IPurchaseOrderService
{
    private readonly IPurchaseOrderRepository _purchaseOrderRepository;

    public PurchaseOrderService(
        IPurchaseOrderRepository repository,
        IMapper mapper)
        : base(repository, mapper)
    {
        _purchaseOrderRepository = repository;
    }

    public async Task<PagedResult<PurchaseOrderDto>> GetPurchaseOrdersAsync(PurchaseOrderQueryDto query)
    {
        return await _purchaseOrderRepository.GetPurchaseOrdersAsync(query);
    }
}
