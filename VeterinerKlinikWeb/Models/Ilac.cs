using System;
using System.Collections.Generic;

namespace VeterinerKlinikWeb.Models;

public partial class Ilac
{
    public int IlacId { get; set; }

    public string Ad { get; set; } = null!;

    public string? Barkod { get; set; }

    public string? Kategori { get; set; }

    public decimal? AlisFiyati { get; set; }

    public decimal? SatisFiyati { get; set; }

    public int StokMiktari { get; set; }

    public int? KritikStok { get; set; }

    public DateOnly? SonKullanmaTarihi { get; set; }

    public virtual ICollection<MuayeneIlac> MuayeneIlacs { get; set; } = new List<MuayeneIlac>();

    public virtual ICollection<SatisDetay> SatisDetays { get; set; } = new List<SatisDetay>();
}
