using System;
using System.Collections.Generic;

namespace Blazer_Prüfung.Models;

public partial class Stundenplaneintrag
{
    public int StundenplaneintragId { get; set; }

    public int KlasseId { get; set; }

    public int LehrerId { get; set; }

    public int SchulzimmerId { get; set; }

    public DateOnly Datum { get; set; }

    public TimeOnly Uhrzeit { get; set; }

    public string? Aufgabenstellung { get; set; }

    public virtual Klasse Klasse { get; set; } = null!;

    public virtual Lehrer Lehrer { get; set; } = null!;

    public virtual Schulzimmer Schulzimmer { get; set; } = null!;
}
