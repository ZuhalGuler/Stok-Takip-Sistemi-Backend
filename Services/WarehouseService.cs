using AutoMapper;
using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.Warehouse;
using StokTakibi.API.Interfaces;
using StokTakibi.API.Models;

namespace StokTakibi.API.Services;

public class WarehouseService
    : GenericService<warehouse, WarehouseDto, CreateWarehouseDto, UpdateWarehouseDto>,
      IWarehouseService
{
    private readonly IWarehouseRepository _warehouseRepository;

    public WarehouseService(
        IWarehouseRepository warehouseRepository,
        IMapper mapper)
        : base(warehouseRepository, mapper)
    {
        _warehouseRepository = warehouseRepository;
    }

    public async Task<PagedResult<WarehouseDto>> GetWarehousesAsync(WarehouseQueryDto query)
    {
        return await _warehouseRepository.GetWarehousesAsync(query);
    }
}