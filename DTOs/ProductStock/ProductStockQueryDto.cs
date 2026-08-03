using StokTakibi.API.DTOs.Common;

namespace StokTakibi.API.DTOs.ProductStock;

public class ProductStockQueryDto : PaginationParams
{
    public string? Search { get; set; }

    public int? WarehouseId { get; set; }

    public int? ProductId { get; set; }

    public bool? CriticalStockOnly { get; set; }

    public string? SortBy { get; set; } = "product_name";

    public bool Desc { get; set; } = false;
}