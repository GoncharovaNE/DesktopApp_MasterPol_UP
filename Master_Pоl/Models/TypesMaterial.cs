using System;
using System.Collections.Generic;

namespace Master_Pоl.Models;

public partial class TypesMaterial
{
    public int IdType { get; set; }

    public string TypeName { get; set; } = null!;

    public double PercentDefectMaterial { get; set; }

    public virtual Material? Material { get; set; }
}
