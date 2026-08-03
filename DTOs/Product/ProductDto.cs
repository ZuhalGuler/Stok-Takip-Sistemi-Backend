namespace StokTakibi.API.DTOs.Product;

public class ProductDto
{
    public int Id { get; set; }

    public int CompanyId { get; set; }

    public int CategoryId { get; set; }

    public string CategoryName { get; set; } = string.Empty;

    public int? BrandId { get; set; }

    public string? BrandName { get; set; }

    public string ProductCode { get; set; } = string.Empty;

    public string Barcode { get; set; } = string.Empty;

    public string? QrCode { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public string? ShortDescription { get; set; }

    public string? Description { get; set; }

    public string? Unit { get; set; }

    public decimal? PurchasePrice { get; set; }

    public decimal? SalePrice { get; set; }

    public decimal? VatRate { get; set; }

    public int? MinimumStock { get; set; }

    public int? MaximumStock { get; set; }

    // ProductStock tablosundan hesaplanacak
    public int CurrentStock { get; set; }

    public string? ImageUrl { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}