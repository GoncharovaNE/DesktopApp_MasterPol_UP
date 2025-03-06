using System;
using System.Collections.Generic;

namespace Master_Pоl.Models;

public partial class Product
{
    public int IdProduct { get; set; }

    public int Article { get; set; }

    public int TypeProduct { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public string? Picture { get; set; }

    public decimal MinimumCostForPartner { get; set; }

    public int? HistoryChangesMinimumCostPartner { get; set; }

    public string? PackageSizeLengthWidthHeight { get; set; }

    public int? WeightWithoutPackaging { get; set; }

    public int? WeightWithPackaging { get; set; }

    public string? QualityCertificateScannedDocument { get; set; }

    public long? StandardNumber { get; set; }

    public TimeOnly? ProductionTime { get; set; }

    public decimal? CostPrice { get; set; }

    public int? WorkshopNumber { get; set; }

    public int? NumberPeopleProduction { get; set; }

    public virtual HistoryChangesMinimumCostPartner? HistoryChangesMinimumCostPartnerNavigation { get; set; }

    public virtual ICollection<MaterialsProduct> MaterialsProducts { get; set; } = new List<MaterialsProduct>();

    public virtual ICollection<PartnersProduct> PartnersProducts { get; set; } = new List<PartnersProduct>();

    public virtual TypesProduct TypeProductNavigation { get; set; } = null!;
}
