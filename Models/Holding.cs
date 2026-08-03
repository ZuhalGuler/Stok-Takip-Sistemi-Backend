using System;
using System.Collections.Generic;

namespace StokTakibi.API.Models;

public partial class holding
{
    public int id { get; set; }

    public string holding_code { get; set; } = null!;

    public string holding_name { get; set; } = null!;

    public string? email { get; set; }

    public string? phone { get; set; }

    public string? tax_number { get; set; }

    public string? tax_office { get; set; }

    public string? address { get; set; }

    public string? city { get; set; }

    public string? district { get; set; }

    public string? logo { get; set; }

    public string? description { get; set; }

    public bool? is_active { get; set; }

    public DateTime? created_at { get; set; }

    public DateTime? updated_at { get; set; }

    public virtual ICollection<company> companies { get; set; } = new List<company>();
}
