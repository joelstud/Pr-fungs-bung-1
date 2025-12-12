using System;
using System.Collections.Generic;

namespace Projektübung_1.Models;

public partial class Kleidung
{
    public int KleidungId { get; set; }

    public string Name { get; set; } = null!;

    public string Kategorie { get; set; } = null!;

    public string Farbe { get; set; } = null!;

    public string Groesse { get; set; } = null!;

    public string Material { get; set; } = null!;

    public decimal Preis { get; set; }

    public int Lagerbestand { get; set; }

    public DateTime Erstellungsdatum { get; set; }
}
