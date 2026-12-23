using System;
using System.Collections.Generic;

namespace VeterinerKlinikWeb.Models;

public partial class Sati
{
    public int SatisId { get; set; }

    public DateTime? Tarih { get; set; }

    public decimal? ToplamTutar { get; set; }

    public virtual ICollection<SatisDetay> SatisDetays { get; set; } = new List<SatisDetay>();
}
