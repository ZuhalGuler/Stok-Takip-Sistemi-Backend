using System;
using System.Collections.Generic;

namespace StokTakibi.API.Models;

public partial class task
{
    public int id { get; set; }

    public int company_id { get; set; }

    public string task_code { get; set; } = null!;

    public string title { get; set; } = null!;

    public string? description { get; set; }

    public string? priority { get; set; }

    public string? status { get; set; }

    public DateTime? start_date { get; set; }

    public DateTime? due_date { get; set; }

    public DateTime? completed_date { get; set; }

    public int created_by { get; set; }

    public bool? is_active { get; set; }

    public DateTime? created_at { get; set; }

    public DateTime? updated_at { get; set; }

    public virtual company company { get; set; } = null!;

    public virtual user created_byNavigation { get; set; } = null!;

    public virtual ICollection<task_assignment> task_assignments { get; set; } = new List<task_assignment>();
}
