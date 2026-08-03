using System;
using System.Collections.Generic;

namespace StokTakibi.API.Models;

public partial class role_permission
{
    public int id { get; set; }

    public int role_id { get; set; }

    public int permission_id { get; set; }

    public DateTime? created_at { get; set; }

    public virtual permission permission { get; set; } = null!;

    public virtual role role { get; set; } = null!;
}
