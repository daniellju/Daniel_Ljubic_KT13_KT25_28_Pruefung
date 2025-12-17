using System;
using System.Collections.Generic;

namespace Blazer_Prüfung.Models;

public partial class Schulzimmer
{
    public int SchulzimmerId { get; set; }

    public string Bezeichnung { get; set; } = null!;

    public virtual ICollection<Stundenplaneintrag> Stundenplaneintrags { get; set; } = new List<Stundenplaneintrag>();
}
