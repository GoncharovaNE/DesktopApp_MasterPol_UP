using System;
using System.Collections.Generic;

namespace Master_Pоl.Models;

public partial class Supplier
{
    public int IdSupplier { get; set; }

    public int TypeSuppliers { get; set; }

    public string Title { get; set; } = null!;

    public long Inn { get; set; }

    public virtual ICollection<SupplyHistoryMaterial> SupplyHistoryMaterials { get; set; } = new List<SupplyHistoryMaterial>();

    public virtual TypesSupplier TypeSuppliersNavigation { get; set; } = null!;
}
