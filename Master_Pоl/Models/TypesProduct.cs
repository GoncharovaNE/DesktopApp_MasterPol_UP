using System;
using System.Collections.Generic;

namespace Master_Pоl.Models;

public partial class TypesProduct
{
    public int IdType { get; set; }

    public string TypeName { get; set; } = null!;

    public double ProductTypeCoefficient { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
