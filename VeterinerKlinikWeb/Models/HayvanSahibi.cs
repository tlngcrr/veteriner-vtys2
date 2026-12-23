using System;
using System.Collections.Generic;

namespace VeterinerKlinikWeb.Models;

public partial class HayvanSahibi
{
    public int SahibId { get; set; }

    public string AdSoyad { get; set; } = null!;

    public string? Telefon { get; set; }

    public int? KoyId { get; set; }

    public virtual ICollection<Hayvan> Hayvans { get; set; } = new List<Hayvan>();

    public virtual Koy? Koy { get; set; }
}
