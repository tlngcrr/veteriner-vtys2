using System;
using System.Collections.Generic;

namespace VeterinerKlinikWeb.Models;

public partial class MuayeneIlac
{
    public int MuayeneIlacId { get; set; }

    public int? MuayeneId { get; set; }

    public int? IlacId { get; set; }

    public int Adet { get; set; }

    public decimal Ucret { get; set; }

    public virtual Ilac? Ilac { get; set; }

    public virtual Muayene? Muayene { get; set; }
}
