using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinikWeb.Models;
using VeterinerKlinikWeb.Models.ViewModels;

namespace VeterinerKlinikWeb.Controllers
{
    public class RaporController : Controller
    {
        private readonly Db89425Context _context;

        public RaporController(Db89425Context context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var satisTutarlari = await _context.Satis
                .AsNoTracking()
                .Where(s => s.Tarih.HasValue)
                .Select(s => new { Tarih = s.Tarih!.Value, Tutar = s.ToplamTutar ?? 0m })
                .ToListAsync();

            var muayeneTutarlari = await _context.Muayenes
                .AsNoTracking()
                .Where(m => m.Tarih.HasValue)
                .Select(m => new { Tarih = m.Tarih!.Value, Tutar = m.MuayeneUcreti ?? 0m })
                .ToListAsync();

            var muayeneIlacTutarlari = await _context.MuayeneIlacs
                .AsNoTracking()
                .Where(mi => mi.Muayene != null && mi.Muayene.Tarih.HasValue)
                .Select(mi => new { Tarih = mi.Muayene!.Tarih!.Value, Tutar = mi.Ucret })
                .ToListAsync();

            var aylikCiro = satisTutarlari
                .Concat(muayeneTutarlari)
                .Concat(muayeneIlacTutarlari)
                .GroupBy(x => new { x.Tarih.Year, x.Tarih.Month })
                .Select(g => new AylikCiroItem
                {
                    Yil = g.Key.Year,
                    Ay = g.Key.Month,
                    ToplamCiro = g.Sum(x => x.Tutar)
                })
                .OrderByDescending(x => x.Yil)
                .ThenByDescending(x => x.Ay)
                .ToList();

            var koyGelir = await _context.Koys
                .AsNoTracking()
                .Select(k => new KoyGelirItem
                {
                    KoyAdi = k.KoyAdi,
                    MuayeneSayisi = k.Muayenes.Count,
                    ToplamGelir = k.Muayenes.Sum(m => m.MuayeneUcreti ?? 0m)
                })
                .OrderByDescending(x => x.ToplamGelir)
                .ToListAsync();

            var cokSatilan = await _context.SatisDetays
                .AsNoTracking()
                .Where(sd => sd.Ilac != null)
                .GroupBy(sd => sd.Ilac!.Ad)
                .Select(g => new CokSatilanItem
                {
                    IlacAdi = g.Key,
                    SatilanAdet = g.Sum(x => x.Adet),
                    Ciro = g.Sum(x => x.Adet * x.BirimFiyat)
                })
                .OrderByDescending(x => x.SatilanAdet)
                .Take(5)
                .ToListAsync();

            var vm = new RaporViewModel
            {
                AylikCiro = aylikCiro,
                KoyGelir = koyGelir,
                CokSatilan = cokSatilan
            };

            return View(vm);
        }
    }
}
