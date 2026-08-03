using System;
using System.Collections.Generic;

namespace StokTakibi.API.Models;

public partial class product
{
    public int id { get; set; }

    public int company_id { get; set; }

    public int category_id { get; set; }

    public int? brand_id { get; set; }

    public string product_code { get; set; } = null!;

    public string barcode { get; set; } = null!;

    public string? qr_code { get; set; }

    public string product_name { get; set; } = null!;

    public string? short_description { get; set; }

    public string? description { get; set; }

    public string? unit { get; set; }

    public decimal? purchase_price { get; set; }

    public decimal? sale_price { get; set; }

    public decimal? vat_rate { get; set; }

    public int? minimum_stock { get; set; }

    public int? maximum_stock { get; set; }

    public string? image_url { get; set; }

    public bool? is_active { get; set; }

    public DateTime? created_at { get; set; }

    public DateTime? updated_at { get; set; }

    public virtual brand? brand { get; set; }

    public virtual category category { get; set; } = null!;

    public virtual company company { get; set; } = null!;

    public virtual ICollection<product_stock> product_stocks { get; set; } = new List<product_stock>();

    public virtual ICollection<purchase_order_item> purchase_order_items { get; set; } = new List<purchase_order_item>();

    public virtual ICollection<sales_order_item> sales_order_items { get; set; } = new List<sales_order_item>();

    public virtual ICollection<stock_movement> stock_movements { get; set; } = new List<stock_movement>();
}
