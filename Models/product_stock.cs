using System;
using System.Collections.Generic;

namespace StokTakibi.API.Models;

public partial class product_stock
{
    public int id { get; set; }

    public int product_id { get; set; }

    public int warehouse_id { get; set; }

    public string? location_code { get; set; }

    public string? aisle { get; set; }

    public string? shelf { get; set; }

    public string? bin { get; set; }

    public string? lot_number { get; set; }

    public string? serial_number { get; set; }

    public DateOnly? expiry_date { get; set; }

    public int quantity { get; set; }

    public int reserved_quantity { get; set; }

    public int damaged_quantity { get; set; }

    public int? critical_stock_level { get; set; }

    public DateTime? last_stock_count { get; set; }

    public bool? is_active { get; set; }

    public DateTime? created_at { get; set; }

    public DateTime? updated_at { get; set; }

    public virtual product product { get; set; } = null!;

    public virtual warehouse warehouse { get; set; } = null!;
}
