using System;
using System.Collections.Generic;

namespace Milan_Moewert_Terminverwaltung_2026.Models;

public partial class Besprechung
{
    public int BesprechungId { get; set; }

    public int AbteilungId { get; set; }

    public int MitarbeiterId { get; set; }

    public DateTime ZeitraumVon { get; set; }

    public DateTime ZeitraumBis { get; set; }

    public string? Thema { get; set; }

    public virtual Abteilung Abteilung { get; set; } = null!;

    public virtual Mitarbeiter Mitarbeiter { get; set; } = null!;
}
