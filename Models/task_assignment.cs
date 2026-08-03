using System;
using System.Collections.Generic;

namespace StokTakibi.API.Models;

public partial class task_assignment
{
    public int id { get; set; }

    public int task_id { get; set; }

    public int assigned_to { get; set; }

    public int assigned_by { get; set; }

    public DateTime? assigned_date { get; set; }

    public string? note { get; set; }

    public bool? is_read { get; set; }

    public bool? is_completed { get; set; }

    public DateTime? completed_date { get; set; }

    public virtual user assigned_byNavigation { get; set; } = null!;

    public virtual user assigned_toNavigation { get; set; } = null!;

    public virtual task task { get; set; } = null!;
}
