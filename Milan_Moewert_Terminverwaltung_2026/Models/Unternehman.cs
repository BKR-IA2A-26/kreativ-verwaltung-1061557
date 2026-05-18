using System;
using System.Collections.Generic;

namespace Milan_Moewert_Terminverwaltung_2026.Models;

public partial class Unternehman
{
    public int UnternehmenId { get; set; }

    public string Name { get; set; } = null!;

    public string Strasse { get; set; } = null!;

    public string Plz { get; set; } = null!;

    public int StandortId { get; set; }

    public virtual ICollection<Abteilung> Abteilungs { get; set; } = new List<Abteilung>();

    public virtual Standort Standort { get; set; } = null!;
}
