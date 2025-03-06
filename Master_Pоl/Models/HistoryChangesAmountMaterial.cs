using System;
using System.Collections.Generic;

namespace Master_Pоl.Models;

public partial class HistoryChangesAmountMaterial
{
    public int IdHistory { get; set; }

    public decimal PrevValue { get; set; }

    public decimal CurrValue { get; set; }

    public DateOnly DateChange { get; set; }

    public virtual ICollection<Material> Materials { get; set; } = new List<Material>();
}
