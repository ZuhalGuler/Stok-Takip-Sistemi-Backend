namespace StokTakibi.API.DTOs.ProductStock;

public class CreateProductStockDto
{
    public int ProductId { get; set; }

    public int WarehouseId { get; set; }

    public string? LocationCode { get; set; }

    public string? Aisle { get; set; }

    public string? Shelf { get; set; }

    public string? Bin { get; set; }

    public string? LotNumber { get; set; }

    public string? SerialNumber { get; set; }

    public DateOnly? ExpiryDate { get; set; }

    public int Quantity { get; set; }

    public int ReservedQuantity { get; set; }

    public int DamagedQuantity { get; set; }

    public int? CriticalStockLevel { get; set; }

    public bool? IsActive { get; set; } = true;
}