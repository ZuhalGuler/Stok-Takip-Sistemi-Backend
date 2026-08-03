using System.ComponentModel.DataAnnotations;

namespace StokTakibi.API.DTOs.PurchaseOrder;

public class CreatePurchaseOrderDto
{
    [Required]
    public int CompanyId { get; set; }

    [Required]
    public int SupplierId { get; set; }

    [Required]
    public string OrderNo { get; set; } = string.Empty;

    public DateOnly? OrderDate { get; set; }

    public DateOnly? ExpectedDate { get; set; }

    public string? Status { get; set; }

    public decimal? TotalAmount { get; set; }

    public int? CreatedBy { get; set; }

    public List<CreatePurchaseOrderItemDto> Items { get; set; } = new();
}