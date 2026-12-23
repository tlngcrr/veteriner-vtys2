using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinikWeb.Models;

namespace VeterinerKlinikWeb.Controllers
{
    public class MuayeneController : Controller
    {
        private readonly Db89425Context _context;

        public MuayeneController(Db89425Context context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            await FormVerileriniYukleAsync();

            var muayeneler = await _context.Muayenes
                .AsNoTracking()
                .Include(m => m.Koy)
                .Include(m => m.Hayvan)
                    .ThenInclude(h => h!.Sahib)
                .Include(m => m.MuayeneIlacs)
                .OrderByDescending(m => m.MuayeneId)
                .Take(25)
                .ToListAsync();

            return View(muayeneler);
        }

        public async Task<IActionResult> Detay(int id)
        {
            var muayene = await _context.Muayenes
                .AsNoTracking()
                .Include(m => m.Koy)
                .Include(m => m.Hayvan)
                    .ThenInclude(h => h!.Sahib)
                .Include(m => m.MuayeneIlacs)
                    .ThenInclude(mi => mi.Ilac)
                .FirstOrDefaultAsync(m => m.MuayeneId == id);

            if (muayene == null)
            {
                TempData["Hata"] = "Muayene kaydı bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Ilaclar = await _context.Ilacs
                .AsNoTracking()
                .Where(i => i.StokMiktari > 0)
                .OrderBy(i => i.Ad)
                .ToListAsync();

            return View(muayene);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Kaydet(int koyId, int hayvanId, string teshis, decimal muayeneUcreti, int? ilacId, int adet = 1)
        {
            if (string.IsNullOrWhiteSpace(teshis))
            {
                TempData["Hata"] = "Teşhis alanı boş bırakılamaz.";
                return RedirectToAction(nameof(Index));
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                Ilac? ilac = null;
                if (ilacId.HasValue && ilacId.Value > 0)
                {
                    if (adet <= 0)
                    {
                        TempData["Hata"] = "İlaç adedi en az 1 olmalıdır.";
                        return RedirectToAction(nameof(Index));
                    }

                    ilac = await _context.Ilacs.FirstOrDefaultAsync(i => i.IlacId == ilacId.Value);
                    if (ilac == null)
                    {
                        TempData["Hata"] = "Seçilen ilaç bulunamadı.";
                        return RedirectToAction(nameof(Index));
                    }

                    if (ilac.StokMiktari < adet)
                    {
                        TempData["Hata"] = $"Yetersiz ilaç stoğu! Mevcut stok: {ilac.StokMiktari}";
                        return RedirectToAction(nameof(Index));
                    }
                }

                var muayene = new Muayene
                {
                    Tarih = DateTime.Now,
                    KoyId = koyId,
                    HayvanId = hayvanId,
                    Teshis = teshis.Trim(),
                    MuayeneUcreti = muayeneUcreti
                };

                _context.Muayenes.Add(muayene);
                await _context.SaveChangesAsync();

                if (ilac != null)
                {
                    var birimFiyat = ilac.SatisFiyati ?? 0m;
                    var muayeneIlac = new MuayeneIlac
                    {
                        MuayeneId = muayene.MuayeneId,
                        IlacId = ilac.IlacId,
                        Adet = adet,
                        Ucret = birimFiyat * adet
                    };

                    _context.MuayeneIlacs.Add(muayeneIlac);
                    ilac.StokMiktari -= adet;
                    await _context.SaveChangesAsync();
                }

                await transaction.CommitAsync();
                TempData["Basari"] = "Muayene kaydı başarıyla oluşturuldu.";
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                TempData["Hata"] = "Muayene kaydedilirken bir hata oluştu.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Duzenle(int id)
        {
            var muayene = await _context.Muayenes.FindAsync(id);
            if (muayene == null)
            {
                TempData["Hata"] = "Düzenlenecek muayene bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            await FormVerileriniYukleAsync();
            return View(muayene);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Duzenle(int id, Muayene model)
        {
            if (id != model.MuayeneId)
                return NotFound();

            var mevcut = await _context.Muayenes.FindAsync(id);
            if (mevcut == null)
            {
                TempData["Hata"] = "Güncellenecek muayene bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            if (string.IsNullOrWhiteSpace(model.Teshis))
            {
                ViewBag.Hata = "Teşhis alanı boş bırakılamaz.";
                await FormVerileriniYukleAsync();
                return View(model);
            }

            mevcut.Tarih = model.Tarih ?? mevcut.Tarih;
            mevcut.KoyId = model.KoyId;
            mevcut.HayvanId = model.HayvanId;
            mevcut.Teshis = model.Teshis.Trim();
            mevcut.MuayeneUcreti = model.MuayeneUcreti;

            await _context.SaveChangesAsync();
            TempData["Basari"] = "Muayene kaydı güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Sil(int id)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var muayene = await _context.Muayenes
                    .Include(m => m.MuayeneIlacs)
                    .FirstOrDefaultAsync(m => m.MuayeneId == id);

                if (muayene == null)
                {
                    TempData["Hata"] = "Silinecek muayene kaydı bulunamadı.";
                    return RedirectToAction(nameof(Index));
                }

                foreach (var mi in muayene.MuayeneIlacs)
                {
                    if (mi.IlacId.HasValue)
                    {
                        var ilac = await _context.Ilacs.FindAsync(mi.IlacId.Value);
                        if (ilac != null)
                        {
                            ilac.StokMiktari += mi.Adet;
                        }
                    }
                }

                _context.MuayeneIlacs.RemoveRange(muayene.MuayeneIlacs);
                _context.Muayenes.Remove(muayene);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                TempData["Basari"] = "Muayene kaydı silindi ve reçetedeki ilaç stokları iade edildi.";
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                TempData["Hata"] = "Muayene silinirken bir hata oluştu.";
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task FormVerileriniYukleAsync()
        {
            ViewBag.Koyler = await _context.Koys
                .AsNoTracking()
                .OrderBy(k => k.KoyAdi)
                .ToListAsync();

            ViewBag.Hayvanlar = await _context.Hayvans
                .AsNoTracking()
                .Include(h => h.Sahib)
                .OrderBy(h => h.Tur)
                .ThenBy(h => h.KupeNo)
                .ToListAsync();

            ViewBag.Ilaclar = await _context.Ilacs
                .AsNoTracking()
                .Where(i => i.StokMiktari > 0)
                .OrderBy(i => i.Ad)
                .ToListAsync();
        }
    }
}
