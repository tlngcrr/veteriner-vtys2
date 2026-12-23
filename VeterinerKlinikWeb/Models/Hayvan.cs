using System;
using System.Collections.Generic;

namespace VeterinerKlinikWeb.Models;

public partial class Hayvan
{
    public int HayvanId { get; set; }

    public string Tur { get; set; } = null!;

    public string? KupeNo { get; set; }

    public int? SahibId { get; set; }

    public virtual ICollection<Muayene> Muayenes { get; set; } = new List<Muayene>();

    public virtual HayvanSahibi? Sahib { get; set; }
}
