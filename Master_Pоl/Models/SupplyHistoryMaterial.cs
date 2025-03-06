using System;
using System.Collections.Generic;

namespace Master_Pоl.Models;

public partial class SupplyHistoryMaterial
{
    public int Id { get; set; }

    public int Supplier { get; set; }

    public int Material { get; set; }

    public int NumberOfMaterial { get; set; }

    public DateOnly DateOfSale { get; set; }

    public virtual Material MaterialNavigation { get; set; } = null!;

    public virtual Supplier SupplierNavigation { get; set; } = null!;
}
