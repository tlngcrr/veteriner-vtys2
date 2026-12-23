using System;
using System.Collections.Generic;

namespace VeterinerKlinikWeb.Models;

public partial class Koy
{
    public int KoyId { get; set; }

    public string KoyAdi { get; set; } = null!;

    public string? Ilce { get; set; }

    public string? Il { get; set; }

    public string? Kapino { get; set; }

    public virtual ICollection<HayvanSahibi> HayvanSahibis { get; set; } = new List<HayvanSahibi>();

    public virtual ICollection<Muayene> Muayenes { get; set; } = new List<Muayene>();
}
