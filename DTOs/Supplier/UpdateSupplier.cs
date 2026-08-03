namespace StokTakibi.API.DTOs.Supplier;

public class UpdateSupplierDto
{
    public int Id { get; set; }

    public int CompanyId { get; set; }

    public string SupplierCode { get; set; } = string.Empty;

    public string SupplierName { get; set; } = string.Empty;

    public string? ContactPerson { get; set; }

    public string? Email { get; set; }

    public string? Phone { get; set; }

    public string? Website { get; set; }

    public string? TaxNumber { get; set; }

    public string? TaxOffice { get; set; }

    public string? City { get; set; }

    public string? District { get; set; }

    public string? Address { get; set; }

    public string? Iban { get; set; }

    public string? BankName { get; set; }

    public string? Description { get; set; }

    public bool? IsActive { get; set; }
}