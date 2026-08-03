using System;
using System.Collections.Generic;

namespace StokTakibi.API.Models;

public partial class purchase_order
{
    public int id { get; set; }

    public int company_id { get; set; }

    public int supplier_id { get; set; }

    public string order_no { get; set; } = null!;

    public DateOnly? order_date { get; set; }

    public DateOnly? expected_date { get; set; }

    public string? status { get; set; }

    public decimal? total_amount { get; set; }

    public int? created_by { get; set; }

    public DateTime? created_at { get; set; }

    public virtual company company { get; set; } = null!;

    public virtual user? created_byNavigation { get; set; }

    public virtual ICollection<purchase_order_item> purchase_order_items { get; set; } = new List<purchase_order_item>();

    public virtual supplier supplier { get; set; } = null!;
}
