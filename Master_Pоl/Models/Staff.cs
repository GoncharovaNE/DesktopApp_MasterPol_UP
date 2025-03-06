using System;
using System.Collections.Generic;

namespace Master_Pоl.Models;

public partial class Staff
{
    public int IdStaff { get; set; }

    public string Fio { get; set; } = null!;

    public DateOnly Birthday { get; set; }

    public int PassportSeries { get; set; }

    public int PassportNumber { get; set; }

    public DateOnly DateOfIssue { get; set; }

    public string IssuedByWhom { get; set; } = null!;

    public long PersonalAccount { get; set; }

    public string NameBank { get; set; } = null!;

    public long Bic { get; set; }

    public long Inn { get; set; }

    public long Kpp { get; set; }

    public long KS { get; set; }

    public bool? HavingFamily { get; set; }

    public string? HealthStatus { get; set; }
}
