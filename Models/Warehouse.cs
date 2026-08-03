using System;
using System.Collections.Generic;

namespace StokTakibi.API.Models;

public partial class warehouse
{
    public int id { get; set; }

    public int company_id { get; set; }

    public int? manager_id { get; set; }

    public string warehouse_code { get; set; } = null!;

    public string warehouse_name { get; set; } = null!;

    public string? warehouse_type { get; set; }

    public string? phone { get; set; }

    public string? email { get; set; }

    public string? city { get; set; }

    public string? district { get; set; }

    public string? address { get; set; }

    public int? capacity { get; set; }

    public string? description { get; set; }

    public bool? is_active { get; set; }

    public DateTime? created_at { get; set; }

    public DateTime? updated_at { get; set; }

    public virtual company company { get; set; } = null!;

    public virtual user? manager { get; set; }

    public virtual ICollection<product_stock> product_stocks { get; set; } = new List<product_stock>();

    public virtual ICollection<stock_movement> stock_movementsource_warehouses { get; set; } = new List<stock_movement>();

    public virtual ICollection<stock_movement> stock_movementtarget_warehouses { get; set; } = new List<stock_movement>();
}
