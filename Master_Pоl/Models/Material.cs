using System;
using System.Collections.Generic;

namespace Master_Pоl.Models;

public partial class Material
{
    public int IdMaterial { get; set; }

    public int IdType { get; set; }

    public string Title { get; set; } = null!;

    public int QuantityPerPackage { get; set; }

    public int HistoryChangesAmountMaterial { get; set; }

    public string UnitOfMeasurement { get; set; } = null!;

    public string? Description { get; set; }

    public string? Picture { get; set; }

    public decimal Cost { get; set; }

    public int QuantityInStock { get; set; }

    public int MinimumAllowedQuantity { get; set; }

    public virtual HistoryChangesAmountMaterial HistoryChangesAmountMaterialNavigation { get; set; } = null!;

    public virtual TypesMaterial IdMaterialNavigation { get; set; } = null!;

    public virtual ICollection<MaterialsProduct> MaterialsProducts { get; set; } = new List<MaterialsProduct>();

    public virtual ICollection<SupplyHistoryMaterial> SupplyHistoryMaterials { get; set; } = new List<SupplyHistoryMaterial>();
}
