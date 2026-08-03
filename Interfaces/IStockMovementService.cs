using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.StockMovement;
using StokTakibi.API.Models;

namespace StokTakibi.API.Interfaces;

public interface IStockMovementService
    : IGenericService<StockMovementDto, CreateStockMovementDto, UpdateStockMovementDto>
{
    Task<PagedResult<StockMovementDto>> GetStockMovementsAsync(
        StockMovementQueryDto query);
}