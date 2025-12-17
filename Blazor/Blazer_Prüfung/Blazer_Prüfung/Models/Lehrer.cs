using System;
using System.Collections.Generic;

namespace Blazer_Prüfung.Models;

public partial class Lehrer
{
    public int LehrerId { get; set; }

    public string Vorname { get; set; } = null!;

    public string Nachname { get; set; } = null!;

    public virtual ICollection<Stundenplaneintrag> Stundenplaneintrags { get; set; } = new List<Stundenplaneintrag>();
}
