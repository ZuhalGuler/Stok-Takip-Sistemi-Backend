using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.Warehouse;
using StokTakibi.API.Models;

namespace StokTakibi.API.Interfaces;

public interface IWarehouseRepository : IGenericRepository<warehouse>
{
    Task<PagedResult<WarehouseDto>> GetWarehousesAsync(WarehouseQueryDto query);
}