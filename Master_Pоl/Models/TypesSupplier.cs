using System;
using System.Collections.Generic;

namespace Master_Pоl.Models;

public partial class TypesSupplier
{
    public int IdType { get; set; }

    public string TypeName { get; set; } = null!;

    public virtual ICollection<Supplier> Suppliers { get; set; } = new List<Supplier>();
}
