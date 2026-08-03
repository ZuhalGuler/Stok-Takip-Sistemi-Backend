using System;
using System.Collections.Generic;

namespace StokTakibi.API.Models;

public partial class sales_order
{
    public int id { get; set; }

    public int company_id { get; set; }

    public int customer_id { get; set; }

    public string? order_no { get; set; }

    public DateOnly? order_date { get; set; }

    public string? status { get; set; }

    public decimal? total_amount { get; set; }

    public int? created_by { get; set; }

    public DateTime? created_at { get; set; }

    public virtual company company { get; set; } = null!;

    public virtual user? created_byNavigation { get; set; }

    public virtual customer customer { get; set; } = null!;

    public virtual ICollection<sales_order_item> sales_order_items { get; set; } = new List<sales_order_item>();
}
