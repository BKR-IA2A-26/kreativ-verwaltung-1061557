using System;
using System.Collections.Generic;

namespace Milan_Moewert_Terminverwaltung_2026.Models;

public partial class Abteilung
{
    public int AbteilungId { get; set; }

    public string NameAbteilung { get; set; } = null!;

    public int UnternehmenId { get; set; }

    public virtual ICollection<Besprechung> Besprechungs { get; set; } = new List<Besprechung>();

    public virtual ICollection<Mitarbeiter> Mitarbeiters { get; set; } = new List<Mitarbeiter>();

    public virtual Unternehman Unternehmen { get; set; } = null!;
}
