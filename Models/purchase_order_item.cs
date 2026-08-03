using System;
using System.Collections.Generic;

namespace StokTakibi.API.Models;

public partial class purchase_order_item
{
    public int id { get; set; }

    public int purchase_order_id { get; set; }

    public int product_id { get; set; }

    public int quantity { get; set; }

    public decimal? unit_price { get; set; }

    public decimal? total_price { get; set; }

    public virtual product product { get; set; } = null!;

    public virtual purchase_order purchase_order { get; set; } = null!;
}
