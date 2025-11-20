using System;
using System.Collections.Generic;

namespace eSmartMeter.Entities;

public partial class Arry
{
    public int Arriesid { get; set; }

    public long Consumerid { get; set; }

    public string Paidstatus { get; set; } = null!;

    public virtual Consumer Consumer { get; set; } = null!;
}
