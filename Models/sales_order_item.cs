using System;
using System.Collections.Generic;

namespace StokTakibi.API.Models;

public partial class sales_order_item
{
    public int id { get; set; }

    public int sales_order_id { get; set; }

    public int product_id { get; set; }

    public int quantity { get; set; }

    public decimal? unit_price { get; set; }

    public decimal? total_price { get; set; }

    public virtual product product { get; set; } = null!;

    public virtual sales_order sales_order { get; set; } = null!;
}
