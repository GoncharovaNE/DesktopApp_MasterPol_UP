using System;
using System.Collections.Generic;

namespace Master_Pоl.Models;

public partial class HistoryChangesMinimumCostPartner
{
    public int IdHistory { get; set; }

    public decimal PrevValue { get; set; }

    public decimal CurrValue { get; set; }

    public DateOnly DateChange { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
