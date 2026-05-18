using System;
using System.Collections.Generic;

namespace Milan_Moewert_Terminverwaltung_2026.Models;

public partial class Mitarbeiter
{
    public int MitarbeiterId { get; set; }

    public string Vorname { get; set; } = null!;

    public string Nachname { get; set; } = null!;

    public string? Telefonnummer { get; set; }

    public string? Email { get; set; }

    public int AbteilungId { get; set; }

    public virtual Abteilung Abteilung { get; set; } = null!;

    public virtual ICollection<Besprechung> Besprechungs { get; set; } = new List<Besprechung>();

    public virtual ICollection<Termine> Termines { get; set; } = new List<Termine>();

    public virtual ICollection<Urlaub> Urlaubs { get; set; } = new List<Urlaub>();
}
