namespace StokTakibi.API.DTOs.Warehouse;

public class UpdateWarehouseDto
{
    public int Id { get; set; }

    public int CompanyId { get; set; }

    public int? ManagerId { get; set; }

    public string WarehouseCode { get; set; } = string.Empty;

    public string WarehouseName { get; set; } = string.Empty;

    public string? WarehouseType { get; set; }

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public string? City { get; set; }

    public string? District { get; set; }

    public string? Address { get; set; }

    public int? Capacity { get; set; }

    public string? Description { get; set; }

    public bool? IsActive { get; set; }
}