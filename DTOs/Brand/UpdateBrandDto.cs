namespace StokTakibi.API.DTOs.Brand;

public class UpdateBrandDto
{
    public int Id { get; set; }

    public int CompanyId { get; set; }

    public string BrandCode { get; set; } = string.Empty;

    public string BrandName { get; set; } = string.Empty;

    public string? LogoUrl { get; set; }

    public string? Website { get; set; }

    public string? Email { get; set; }

    public string? Phone { get; set; }

    public string? Description { get; set; }

    public bool? IsActive { get; set; }
}