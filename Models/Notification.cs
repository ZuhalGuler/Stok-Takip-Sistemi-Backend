using System;
using System.Collections.Generic;

namespace StokTakibi.API.Models;

public partial class notification
{
    public int id { get; set; }

    public int company_id { get; set; }

    public int user_id { get; set; }

    public string title { get; set; } = null!;

    public string message { get; set; } = null!;

    public string? notification_type { get; set; }

    public string? related_table { get; set; }

    public int? related_id { get; set; }

    public bool? is_read { get; set; }

    public DateTime? read_at { get; set; }

    public DateTime? created_at { get; set; }

    public virtual company company { get; set; } = null!;

    public virtual user user { get; set; } = null!;
}
