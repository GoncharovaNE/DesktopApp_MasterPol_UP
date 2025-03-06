using System;
using System.Collections.Generic;

namespace Master_Pоl.Models;

public partial class TypesPartner
{
    public int IdType { get; set; }

    public string TypeName { get; set; } = null!;

    public virtual ICollection<Partner> Partners { get; set; } = new List<Partner>();
}
