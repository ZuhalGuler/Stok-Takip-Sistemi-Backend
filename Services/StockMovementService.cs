using AutoMapper;
using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.StockMovement;
using StokTakibi.API.Interfaces;
using StokTakibi.API.Models;

namespace StokTakibi.API.Services;

public class StockMovementService
    : GenericService<stock_movement, StockMovementDto, CreateStockMovementDto, UpdateStockMovementDto>,
      IStockMovementService
{
    private readonly IStockMovementRepository _repository;

    public StockMovementService(
        IStockMovementRepository repository,
        IMapper mapper)
        : base(repository, mapper)
    {
        _repository = repository;
    }

    public async Task<PagedResult<StockMovementDto>> GetStockMovementsAsync(
        StockMovementQueryDto query)
    {
        return await _repository.GetStockMovementsAsync(query);
    }
}