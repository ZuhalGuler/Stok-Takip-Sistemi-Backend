using System;
using System.Collections.Generic;

namespace StokTakibi.API.Models;

public partial class category
{
    public int id { get; set; }

    public int company_id { get; set; }

    public int? parent_category_id { get; set; }

    public string category_code { get; set; } = null!;

    public string category_name { get; set; } = null!;

    public string? description { get; set; }

    public string? image_url { get; set; }

    public int? sort_order { get; set; }

    public bool? is_active { get; set; }

    public DateTime? created_at { get; set; }

    public DateTime? updated_at { get; set; }

    public virtual ICollection<category> Inverseparent_category { get; set; } = new List<category>();

    public virtual company company { get; set; } = null!;

    public virtual category? parent_category { get; set; }

    public virtual ICollection<product> products { get; set; } = new List<product>();
}
