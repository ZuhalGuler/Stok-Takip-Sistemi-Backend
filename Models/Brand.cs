using System;
using System.Collections.Generic;

namespace StokTakibi.API.Models;

public partial class brand
{
    public int id { get; set; }

    public int company_id { get; set; }

    public string brand_code { get; set; } = null!;

    public string brand_name { get; set; } = null!;

    public string? logo_url { get; set; }

    public string? website { get; set; }

    public string? email { get; set; }

    public string? phone { get; set; }

    public string? description { get; set; }

    public bool? is_active { get; set; }

    public DateTime? created_at { get; set; }

    public DateTime? updated_at { get; set; }

    public virtual company company { get; set; } = null!;

    public virtual ICollection<product> products { get; set; } = new List<product>();
}
