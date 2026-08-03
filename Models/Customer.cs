using System;
using System.Collections.Generic;

namespace StokTakibi.API.Models;

public partial class customer
{
    public int id { get; set; }

    public int company_id { get; set; }

    public string customer_code { get; set; } = null!;

    public string customer_name { get; set; } = null!;

    public string? contact_person { get; set; }

    public string? phone { get; set; }

    public string? email { get; set; }

    public string? tax_number { get; set; }

    public string? city { get; set; }

    public string? district { get; set; }

    public string? address { get; set; }

    public bool? is_active { get; set; }

    public DateTime? created_at { get; set; }

    public DateTime? updated_at { get; set; }

    public virtual company company { get; set; } = null!;

    public virtual ICollection<sales_order> sales_orders { get; set; } = new List<sales_order>();
}
