using System;
using System.Collections.Generic;

namespace VeterinerKlinikWeb.Models;

public partial class SatisDetay
{
    public int SatisDetayId { get; set; }

    public int? SatisId { get; set; }

    public int? IlacId { get; set; }

    public int Adet { get; set; }

    public decimal BirimFiyat { get; set; }

    public virtual Ilac? Ilac { get; set; }

    public virtual Sati? Satis { get; set; }
}
