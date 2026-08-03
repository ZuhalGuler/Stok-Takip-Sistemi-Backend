using System;
using System.Collections.Generic;

namespace StokTakibi.API.Models;

public partial class company
{
    public int id { get; set; }

    public int holding_id { get; set; }

    public string company_code { get; set; } = null!;

    public string company_name { get; set; } = null!;

    public string? company_type { get; set; }

    public string? email { get; set; }

    public string? phone { get; set; }

    public string? website { get; set; }

    public string? tax_number { get; set; }

    public string? tax_office { get; set; }

    public string? mersis_no { get; set; }

    public string? trade_registry_no { get; set; }

    public string? city { get; set; }

    public string? district { get; set; }

    public string? address { get; set; }

    public string? logo { get; set; }

    public int? employee_count { get; set; }

    public string? description { get; set; }

    public bool? is_active { get; set; }

    public DateTime? created_at { get; set; }

    public DateTime? updated_at { get; set; }

    public virtual ICollection<audit_log> audit_logs { get; set; } = new List<audit_log>();

    public virtual ICollection<brand> brands { get; set; } = new List<brand>();

    public virtual ICollection<category> categories { get; set; } = new List<category>();

    public virtual ICollection<customer> customers { get; set; } = new List<customer>();

    public virtual holding holding { get; set; } = null!;

    public virtual ICollection<notification> notifications { get; set; } = new List<notification>();

    public virtual ICollection<product> products { get; set; } = new List<product>();

    public virtual ICollection<purchase_order> purchase_orders { get; set; } = new List<purchase_order>();

    public virtual ICollection<sales_order> sales_orders { get; set; } = new List<sales_order>();

    public virtual ICollection<supplier> suppliers { get; set; } = new List<supplier>();

    public virtual ICollection<task> tasks { get; set; } = new List<task>();

    public virtual ICollection<user> users { get; set; } = new List<user>();

    public virtual ICollection<warehouse> warehouses { get; set; } = new List<warehouse>();
}
