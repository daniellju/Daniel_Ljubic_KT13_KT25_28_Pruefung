using System;
using System.Collections.Generic;

namespace Blazer_Prüfung.Models;

public partial class Klasse
{
    public int KlasseId { get; set; }

    public string Bezeichnung { get; set; } = null!;

    public virtual ICollection<Stundenplaneintrag> Stundenplaneintrags { get; set; } = new List<Stundenplaneintrag>();
}
