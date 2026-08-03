using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.Warehouse;

namespace StokTakibi.API.Interfaces;

public interface IWarehouseService
    : IGenericService<WarehouseDto, CreateWarehouseDto, UpdateWarehouseDto>
{
    Task<PagedResult<WarehouseDto>> GetWarehousesAsync(WarehouseQueryDto query);
}