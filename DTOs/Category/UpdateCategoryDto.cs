namespace StokTakibi.API.DTOs.Category;

public class UpdateCategoryDto
{
    public int Id { get; set; }

    public int CompanyId { get; set; }

    public int? ParentCategoryId { get; set; }

    public string CategoryCode { get; set; } = string.Empty;

    public string CategoryName { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string? ImageUrl { get; set; }

    public int? SortOrder { get; set; }

    public bool? IsActive { get; set; }
}