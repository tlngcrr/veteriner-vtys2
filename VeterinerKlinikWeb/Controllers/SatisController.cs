using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinikWeb.Models;

namespace VeterinerKlinikWeb.Controllers
{
    public class SatisController : Controller
    {
        private readonly Db89425Context _context;

        public SatisController(Db89425Context context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.Ilaclar = await _context.Ilacs
                .AsNoTracking()
                .Where(i => i.StokMiktari > 0)
                .OrderBy(i => i.Ad)
                .ToListAsync();

            var sonSatislar = await _context.Satis
                .AsNoTracking()
                .Include(s => s.SatisDetays)
                    .ThenInclude(sd => sd.Ilac)
                .OrderByDescending(s => s.SatisId)
                .Take(20)
                .ToListAsync();

            return View(sonSatislar);
        }

        public async Task<IActionResult> Detay(int id)
        {
            var satis = await _context.Satis
                .AsNoTracking()
                .Include(s => s.SatisDetays)
                    .ThenInclude(sd => sd.Ilac)
                .FirstOrDefaultAsync(s => s.SatisId == id);

            if (satis == null)
            {
                TempData["Hata"] = "Satış kaydı bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Ilaclar = await _context.Ilacs
                .AsNoTracking()
                .Where(i => i.StokMiktari > 0)
                .OrderBy(i => i.Ad)
                .ToListAsync();

            return View(satis);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SatisYap(int ilacId, int adet)
        {
            if (adet <= 0)
            {
                TempData["Hata"] = "Satış adedi en az 1 olmalıdır.";
                return RedirectToAction(nameof(Index));
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var ilac = await _context.Ilacs.FirstOrDefaultAsync(i => i.IlacId == ilacId);
                if (ilac == null)
                {
                    TempData["Hata"] = "Seçilen ilaç bulunamadı.";
                    return RedirectToAction(nameof(Index));
                }

                if (ilac.StokMiktari < adet)
                {
                    TempData["Hata"] = $"Yetersiz stok! Mevcut stok: {ilac.StokMiktari}";
                    return RedirectToAction(nameof(Index));
                }

                var birimFiyat = ilac.SatisFiyati ?? 0m;
                var satis = new Sati
                {
                    Tarih = DateTime.Now,
                    ToplamTutar = birimFiyat * adet
                };

                _context.Satis.Add(satis);
                await _context.SaveChangesAsync();

                var detay = new SatisDetay
                {
                    SatisId = satis.SatisId,
                    IlacId = ilac.IlacId,
                    Adet = adet,
                    BirimFiyat = birimFiyat
                };

                _context.SatisDetays.Add(detay);
                ilac.StokMiktari -= adet;

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                TempData["Basari"] = "Satış tamamlandı ve stok otomatik düşüldü.";
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                TempData["Hata"] = "Satış işlemi sırasında bir hata oluştu.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Duzenle(int id)
        {
            var satis = await _context.Satis.FindAsync(id);
            if (satis == null)
            {
                TempData["Hata"] = "Düzenlenecek satış kaydı bulunamadı.";
                return RedirectToAction(nameof(Index));
            }
            return View(satis);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Duzenle(int id, Sati model)
        {
            if (id != model.SatisId)
                return NotFound();

            var mevcut = await _context.Satis.FindAsync(id);
            if (mevcut == null)
            {
                TempData["Hata"] = "Güncellenecek satış kaydı bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            mevcut.Tarih = model.Tarih ?? mevcut.Tarih;
            mevcut.ToplamTutar = model.ToplamTutar;
            await _context.SaveChangesAsync();

            TempData["Basari"] = "Satış kaydı güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Sil(int id)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var satis = await _context.Satis
                    .Include(s => s.SatisDetays)
                    .FirstOrDefaultAsync(s => s.SatisId == id);

                if (satis == null)
                {
                    TempData["Hata"] = "Silinecek satış kaydı bulunamadı.";
                    return RedirectToAction(nameof(Index));
                }

                foreach (var detay in satis.SatisDetays)
                {
                    if (detay.IlacId.HasValue)
                    {
                        var ilac = await _context.Ilacs.FindAsync(detay.IlacId.Value);
                        if (ilac != null)
                        {
                            ilac.StokMiktari += detay.Adet;
                        }
                    }
                }

                _context.SatisDetays.RemoveRange(satis.SatisDetays);
                _context.Satis.Remove(satis);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                TempData["Basari"] = "Satış kaydı silindi ve ilgili ilaç stokları iade edildi.";
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                TempData["Hata"] = "Satış silinirken bir hata oluştu.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
