namespace StokTakibi.API.DTOs.Dashboard;

public sealed class DashboardRecentTransactionDto
{
    public int Id { get; init; }
    public DateTime? Date { get; init; }
    public string User { get; init; } = string.Empty;
    public string Action { get; init; } = string.Empty;
    public string Module { get; init; } = "Stok Hareketleri";
    public string Status { get; init; } = string.Empty;
}
