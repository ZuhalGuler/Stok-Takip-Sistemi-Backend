using System;
using System.Collections.Generic;

namespace StokTakibi.API.Models;

public partial class permission
{
    public int id { get; set; }

    public string permission_code { get; set; } = null!;

    public string permission_name { get; set; } = null!;

    public string module_name { get; set; } = null!;

    public string? description { get; set; }

    public bool? is_active { get; set; }

    public DateTime? created_at { get; set; }

    public DateTime? updated_at { get; set; }

    public virtual ICollection<role_permission> role_permissions { get; set; } = new List<role_permission>();
}
