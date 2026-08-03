namespace StokTakibi.API.DTOs.SalesOrder;

public class UpdateSalesOrderDto
{
    public DateOnly? OrderDate { get; set; }

    public string? Status { get; set; }

    public decimal? TotalAmount { get; set; }
}