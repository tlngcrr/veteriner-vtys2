using System;
using System.Collections.Generic;

namespace VeterinerKlinikWeb.Models;

public partial class Muayene
{
    public int MuayeneId { get; set; }

    public DateTime? Tarih { get; set; }

    public int? KoyId { get; set; }

    public int? HayvanId { get; set; }

    public string? Teshis { get; set; }

    public decimal? MuayeneUcreti { get; set; }

    public virtual Hayvan? Hayvan { get; set; }

    public virtual Koy? Koy { get; set; }

    public virtual ICollection<MuayeneIlac> MuayeneIlacs { get; set; } = new List<MuayeneIlac>();
}
