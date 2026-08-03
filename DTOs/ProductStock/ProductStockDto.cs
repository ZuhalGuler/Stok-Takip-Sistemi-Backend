using System;

namespace StokTakibi.API.DTOs.ProductStock;

public class ProductStockDto
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public int WarehouseId { get; set; }

    public string WarehouseName { get; set; } = string.Empty;

    public decimal Quantity { get; set; }

    public decimal MinStock { get; set; }

    public decimal MaxStock { get; set; }

    public bool IsCritical { get; set; }

    public DateTime? UpdatedAt { get; set; }
}