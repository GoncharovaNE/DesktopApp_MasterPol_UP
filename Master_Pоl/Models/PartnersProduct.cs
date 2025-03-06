using System;
using System.Collections.Generic;

namespace Master_Pоl.Models;

public partial class PartnersProduct
{
    public int Id { get; set; }

    public int Product { get; set; }

    public int Partner { get; set; }

    public int NumberOfProducts { get; set; }

    public DateOnly DateOfSale { get; set; }

    public virtual Partner PartnerNavigation { get; set; } = null!;

    public virtual Product ProductNavigation { get; set; } = null!;
}
