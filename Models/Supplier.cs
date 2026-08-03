using System;
using System.Collections.Generic;

namespace StokTakibi.API.Models;

public partial class supplier
{
    public int id { get; set; }

    public int company_id { get; set; }

    public string supplier_code { get; set; } = null!;

    public string supplier_name { get; set; } = null!;

    public string? contact_person { get; set; }

    public string? email { get; set; }

    public string? phone { get; set; }

    public string? website { get; set; }

    public string? tax_number { get; set; }

    public string? tax_office { get; set; }

    public string? city { get; set; }

    public string? district { get; set; }

    public string? address { get; set; }

    public string? iban { get; set; }

    public string? bank_name { get; set; }

    public string? description { get; set; }

    public bool? is_active { get; set; }

    public DateTime? created_at { get; set; }

    public DateTime? updated_at { get; set; }

    public virtual company company { get; set; } = null!;

    public virtual ICollection<purchase_order> purchase_orders { get; set; } = new List<purchase_order>();
}
