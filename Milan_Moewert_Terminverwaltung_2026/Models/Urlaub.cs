using System;
using System.Collections.Generic;

namespace Milan_Moewert_Terminverwaltung_2026.Models;

public partial class Urlaub
{
    public int UrlaubId { get; set; }

    public int MitarbeiterId { get; set; }

    public int Tage { get; set; }

    public DateOnly ZeitraumVon { get; set; }

    public DateOnly ZeitraumBis { get; set; }

    public virtual Mitarbeiter Mitarbeiter { get; set; } = null!;
}
