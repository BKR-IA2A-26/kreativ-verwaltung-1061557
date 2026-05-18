using System;
using System.Collections.Generic;

namespace Milan_Moewert_Terminverwaltung_2026.Models;

public partial class Standort
{
    public int StandortId { get; set; }

    public string Plz { get; set; } = null!;

    public string Ort { get; set; } = null!;

    public virtual ICollection<Unternehman> Unternehmen { get; set; } = new List<Unternehman>();
}
