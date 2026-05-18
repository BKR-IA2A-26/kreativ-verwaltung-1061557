using System;
using System.Collections.Generic;

namespace Milan_Moewert_Terminverwaltung_2026.Models;

public partial class Termine
{
    public int TerminId { get; set; }

    public int MitarbeiterId { get; set; }

    public DateTime ZeitraumVon { get; set; }

    public DateTime ZeitraumBis { get; set; }

    public string? Beschreibung { get; set; }

    public virtual Mitarbeiter Mitarbeiter { get; set; } = null!;
}
