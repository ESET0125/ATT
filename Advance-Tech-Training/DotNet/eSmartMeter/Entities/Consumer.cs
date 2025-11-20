using System;
using System.Collections.Generic;

namespace eSmartMeter.Entities;

public partial class Consumer
{
    public long Consumerid { get; set; }

    public string Name { get; set; } = null!;

    public string? Address { get; set; }

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public int Orgunitid { get; set; }

    public int Tariffid { get; set; }

    public string Status { get; set; } = null!;

    public DateTime Createdat { get; set; }

    public string Createdby { get; set; } = null!;

    public DateTime? Updatedat { get; set; }

    public string? Updatedby { get; set; }

    public virtual ICollection<Arry> Arries { get; set; } = new List<Arry>();

    public virtual ICollection<Billing> Billings { get; set; } = new List<Billing>();

    public virtual ICollection<Meter> Meters { get; set; } = new List<Meter>();

    public virtual Orgunit Orgunit { get; set; } = null!;

    public virtual Tariff Tariff { get; set; } = null!;
}
