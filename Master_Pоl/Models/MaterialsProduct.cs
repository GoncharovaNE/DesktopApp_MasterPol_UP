using System;
using System.Collections.Generic;

namespace Master_Pоl.Models;

public partial class MaterialsProduct
{
    public int Id { get; set; }

    public int Product { get; set; }

    public int Material { get; set; }

    public int NumberOfMaterials { get; set; }

    public virtual Material MaterialNavigation { get; set; } = null!;

    public virtual Product ProductNavigation { get; set; } = null!;
}
