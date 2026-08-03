using System;
using System.Collections.Generic;

namespace StokTakibi.API.Models;

public partial class user
{
    public int id { get; set; }

    public int company_id { get; set; }

    public int role_id { get; set; }

    public string first_name { get; set; } = null!;

    public string last_name { get; set; } = null!;

    public string username { get; set; } = null!;

    public string email { get; set; } = null!;

    public string? phone { get; set; }

    public string password_hash { get; set; } = null!;

    public string? profile_photo { get; set; }

    public string? gender { get; set; }

    public DateOnly? birth_date { get; set; }

    public bool? is_email_verified { get; set; }

    public bool? is_phone_verified { get; set; }

    public DateTime? last_login { get; set; }

    public int? failed_login_count { get; set; }

    public bool? is_active { get; set; }

    public DateTime? created_at { get; set; }

    public DateTime? updated_at { get; set; }

    public virtual ICollection<audit_log> audit_logs { get; set; } = new List<audit_log>();

    public virtual company company { get; set; } = null!;

    public virtual ICollection<notification> notifications { get; set; } = new List<notification>();

    public virtual ICollection<purchase_order> purchase_orders { get; set; } = new List<purchase_order>();

    public virtual role role { get; set; } = null!;

    public virtual ICollection<sales_order> sales_orders { get; set; } = new List<sales_order>();

    public virtual ICollection<stock_movement> stock_movements { get; set; } = new List<stock_movement>();

    public virtual ICollection<task_assignment> task_assignmentassigned_byNavigations { get; set; } = new List<task_assignment>();

    public virtual ICollection<task_assignment> task_assignmentassigned_toNavigations { get; set; } = new List<task_assignment>();

    public virtual ICollection<task> tasks { get; set; } = new List<task>();

    public virtual ICollection<warehouse> warehouses { get; set; } = new List<warehouse>();
}
