using System;
using System.Collections.Generic;

namespace Master_Pоl.Models;

public partial class PlacesOfSale
{
    public int Id { get; set; }

    public int Partner { get; set; }

    public string Address { get; set; } = null!;

    public virtual Partner PartnerNavigation { get; set; } = null!;
}
