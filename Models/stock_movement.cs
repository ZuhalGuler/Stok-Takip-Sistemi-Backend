using System;
using System.Collections.Generic;

namespace StokTakibi.API.Models;

public partial class stock_movement
{
    public int id { get; set; }

    public string movement_no { get; set; } = null!;

    public int product_id { get; set; }

    public int? source_warehouse_id { get; set; }

    public int? target_warehouse_id { get; set; }

    public int user_id { get; set; }

    public string movement_type { get; set; } = null!;

    public int quantity { get; set; }

    public decimal? unit_price { get; set; }

    public decimal? total_price { get; set; }

    public string? invoice_no { get; set; }

    public string? reference_no { get; set; }

    public string? description { get; set; }

    public DateTime? movement_date { get; set; }

    public string? approval_status { get; set; }

    public bool? is_active { get; set; }

    public DateTime? created_at { get; set; }

    public DateTime? updated_at { get; set; }

    public virtual product product { get; set; } = null!;

    public virtual warehouse? source_warehouse { get; set; }

    public virtual warehouse? target_warehouse { get; set; }

    public virtual user user { get; set; } = null!;
}
