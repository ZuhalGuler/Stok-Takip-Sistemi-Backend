namespace StokTakibi.API.DTOs.SalesOrder;

public class CreateSalesOrderDto
{
    public int CompanyId { get; set; }

    public int CustomerId { get; set; }

    public string? OrderNo { get; set; }

    public DateOnly? OrderDate { get; set; }

    public string? Status { get; set; }

    public decimal? TotalAmount { get; set; }

    public int? CreatedBy { get; set; }

    public List<CreateSalesOrderItemDto> Items { get; set; } = new();
}