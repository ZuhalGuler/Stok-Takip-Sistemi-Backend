using System;
using System.Collections.Generic;

namespace StokTakibi.API.Models;

public partial class audit_log
{
    public long id { get; set; }

    public int? company_id { get; set; }

    public int? user_id { get; set; }

    public string action_type { get; set; } = null!;

    public string table_name { get; set; } = null!;

    public long? record_id { get; set; }

    public string? old_data { get; set; }

    public string? new_data { get; set; }

    public string? ip_address { get; set; }

    public string? user_agent { get; set; }

    public DateTime? created_at { get; set; }

    public virtual company? company { get; set; }

    public virtual user? user { get; set; }
}
