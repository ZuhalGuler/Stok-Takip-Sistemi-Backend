namespace StokTakibi.API.DTOs.Product;

public class UpdateProductDto
{
    public int Id { get; set; }

    public int CompanyId { get; set; }

    public int CategoryId { get; set; }

    public int? BrandId { get; set; }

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

    public string? ImageUrl { get; set; }

    public bool? IsActive { get; set; }
}