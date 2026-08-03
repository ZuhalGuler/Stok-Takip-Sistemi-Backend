using System;
using System.Collections.Generic;

namespace StokTakibi.API.Models;

public partial class role
{
    public int id { get; set; }

    public string role_code { get; set; } = null!;

    public string role_name { get; set; } = null!;

    public string? description { get; set; }

    public bool? is_system_role { get; set; }

    public bool? is_active { get; set; }

    public DateTime? created_at { get; set; }

    public DateTime? updated_at { get; set; }

    public virtual ICollection<role_permission> role_permissions { get; set; } = new List<role_permission>();

    public virtual ICollection<user> users { get; set; } = new List<user>();
}
