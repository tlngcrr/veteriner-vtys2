namespace VeterinerKlinikWeb.Models.ViewModels
{
    public class RaporViewModel
    {
        public List<AylikCiroItem> AylikCiro { get; set; } = new();
        public List<KoyGelirItem> KoyGelir { get; set; } = new();
        public List<CokSatilanItem> CokSatilan { get; set; } = new();
    }

    public class AylikCiroItem
    {
        public int Yil { get; set; }
        public int Ay { get; set; }
        public decimal ToplamCiro { get; set; }
    }

    public class KoyGelirItem
    {
        public string KoyAdi { get; set; } = string.Empty;
        public int MuayeneSayisi { get; set; }
        public decimal ToplamGelir { get; set; }
    }

    public class CokSatilanItem
    {
        public string IlacAdi { get; set; } = string.Empty;
        public int SatilanAdet { get; set; }
        public decimal Ciro { get; set; }
    }
}
