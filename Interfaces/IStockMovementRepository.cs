using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.StockMovement;
using StokTakibi.API.Models;

namespace StokTakibi.API.Interfaces;

public interface IStockMovementRepository : IGenericRepository<stock_movement>
{
    Task<PagedResult<StockMovementDto>> GetStockMovementsAsync(
        StockMovementQueryDto query);
}