using System;
using System.Collections.Generic;

namespace Master_Pоl.Models;

public partial class Partner
{
    public int IdPartner { get; set; }

    public int TypePartner { get; set; }

    public string Title { get; set; } = null!;

    public string PartnerLegalAddress { get; set; } = null!;

    public long Inn { get; set; }

    public string Director { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string? Logo { get; set; }

    public int Rating { get; set; }

    public virtual ICollection<PartnersProduct> PartnersProducts { get; set; } = new List<PartnersProduct>();

    public virtual ICollection<PlacesOfSale> PlacesOfSales { get; set; } = new List<PlacesOfSale>();

    public virtual TypesPartner TypePartnerNavigation { get; set; } = null!;
}
