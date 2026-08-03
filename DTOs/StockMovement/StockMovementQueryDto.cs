using StokTakibi.API.DTOs.Common;

namespace StokTakibi.API.DTOs.StockMovement;

public class StockMovementQueryDto : PaginationParams
{
    public string? Search { get; set; }

    public int? ProductId { get; set; }

    public int? WarehouseId { get; set; }

    public string? MovementType { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public string? SortBy { get; set; } = "movement_date";

    public bool Desc { get; set; } = true;
}