using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinikWeb.Models;

namespace VeterinerKlinikWeb.Controllers
{
    public class SatisDetayController : Controller
    {
        private readonly Db89425Context _context;

        public SatisDetayController(Db89425Context context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int? satisId)
        {
            await FormVerileriniYukleAsync();

            var query = _context.SatisDetays
                .AsNoTracking()
                .Include(sd => sd.Satis)
                .Include(sd => sd.Ilac)
                .AsQueryable();

            if (satisId.HasValue)
            {
                query = query.Where(sd => sd.SatisId == satisId.Value);
            }

            var detaylar = await query.OrderByDescending(sd => sd.SatisDetayId).ToListAsync();
            ViewBag.SeciliSatisId = satisId;
            return View(detaylar);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ekle(int satisId, int ilacId, int adet, decimal? birimFiyat, string? returnUrl)
        {
            if (adet <= 0)
            {
                TempData["Hata"] = "Adet en az 1 olmalıdır.";
                return Donus(returnUrl, satisId);
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var satis = await _context.Satis.FindAsync(satisId);
                var ilac = await _context.Ilacs.FindAsync(ilacId);

                if (satis == null || ilac == null)
                {
                    TempData["Hata"] = "Geçerli bir satış fişi ve ilaç seçilmelidir.";
                    return Donus(returnUrl, satisId);
                }

                if (ilac.StokMiktari < adet)
                {
                    TempData["Hata"] = $"Yetersiz stok! Mevcut stok: {ilac.StokMiktari}";
                    return Donus(returnUrl, satisId);
                }

                var fiyat = birimFiyat.HasValue && birimFiyat.Value >= 0
                    ? birimFiyat.Value
                    : (ilac.SatisFiyati ?? 0m);

                var detay = new SatisDetay
                {
                    SatisId = satisId,
                    IlacId = ilacId,
                    Adet = adet,
                    BirimFiyat = fiyat
                };

                _context.SatisDetays.Add(detay);
                ilac.StokMiktari -= adet;

                await _context.SaveChangesAsync();
                await SatisToplamGuncelleAsync(satisId);
                await transaction.CommitAsync();

                TempData["Basari"] = "Satış kalemi eklendi, stok ve toplam tutar güncellendi.";
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                TempData["Hata"] = "Satış kalemi eklenirken bir hata oluştu.";
            }

            return Donus(returnUrl, satisId);
        }

        [HttpGet]
        public async Task<IActionResult> Duzenle(int id)
        {
            var detay = await _context.SatisDetays
                .Include(sd => sd.Ilac)
                .Include(sd => sd.Satis)
                .FirstOrDefaultAsync(sd => sd.SatisDetayId == id);

            if (detay == null)
            {
                TempData["Hata"] = "Düzenlenecek satış detayı bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            await FormVerileriniYukleAsync(detay.IlacId);
            return View(detay);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Duzenle(int id, SatisDetay model)
        {
            if (id != model.SatisDetayId)
                return NotFound();

            if (model.Adet <= 0)
            {
                ViewBag.Hata = "Adet en az 1 olmalıdır.";
                await FormVerileriniYukleAsync(model.IlacId);
                return View(model);
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var mevcut = await _context.SatisDetays.FindAsync(id);
                if (mevcut == null)
                {
                    TempData["Hata"] = "Güncellenecek satış detayı bulunamadı.";
                    return RedirectToAction(nameof(Index));
                }

                var eskiSatisId = mevcut.SatisId;

                if (mevcut.IlacId.HasValue)
                {
                    var eskiIlac = await _context.Ilacs.FindAsync(mevcut.IlacId.Value);
                    if (eskiIlac != null)
                        eskiIlac.StokMiktari += mevcut.Adet;
                }

                if (model.IlacId.HasValue)
                {
                    var yeniIlac = await _context.Ilacs.FindAsync(model.IlacId.Value);
                    if (yeniIlac == null)
                    {
                        await transaction.RollbackAsync();
                        ViewBag.Hata = "Seçilen ilaç bulunamadı.";
                        await FormVerileriniYukleAsync(model.IlacId);
                        return View(model);
                    }

                    if (yeniIlac.StokMiktari < model.Adet)
                    {
                        await transaction.RollbackAsync();
                        ViewBag.Hata = $"Yetersiz stok! Kullanılabilir stok: {yeniIlac.StokMiktari}";
                        await FormVerileriniYukleAsync(model.IlacId);
                        return View(model);
                    }

                    yeniIlac.StokMiktari -= model.Adet;
                }

                mevcut.SatisId = model.SatisId;
                mevcut.IlacId = model.IlacId;
                mevcut.Adet = model.Adet;
                mevcut.BirimFiyat = model.BirimFiyat;

                await _context.SaveChangesAsync();

                if (eskiSatisId.HasValue)
                    await SatisToplamGuncelleAsync(eskiSatisId.Value);
                if (model.SatisId.HasValue && model.SatisId != eskiSatisId)
                    await SatisToplamGuncelleAsync(model.SatisId.Value);

                await transaction.CommitAsync();

                TempData["Basari"] = "Satış detayı, stok ve toplam tutar güncellendi.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                ViewBag.Hata = "Güncelleme sırasında bir hata oluştu.";
                await FormVerileriniYukleAsync(model.IlacId);
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Sil(int id, string? returnUrl)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var detay = await _context.SatisDetays.FindAsync(id);
                if (detay == null)
                {
                    TempData["Hata"] = "Silinecek satış detayı bulunamadı.";
                    return Donus(returnUrl, null);
                }

                var satisId = detay.SatisId;
                if (detay.IlacId.HasValue)
                {
                    var ilac = await _context.Ilacs.FindAsync(detay.IlacId.Value);
                    if (ilac != null)
                        ilac.StokMiktari += detay.Adet;
                }

                _context.SatisDetays.Remove(detay);
                await _context.SaveChangesAsync();

                if (satisId.HasValue)
                    await SatisToplamGuncelleAsync(satisId.Value);

                await transaction.CommitAsync();

                TempData["Basari"] = "Satış kalemi silindi, stok iade edildi ve toplam tutar güncellendi.";
                return Donus(returnUrl, satisId);
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                TempData["Hata"] = "Silme işlemi sırasında bir hata oluştu.";
                return Donus(returnUrl, null);
            }
        }

        private async Task SatisToplamGuncelleAsync(int satisId)
        {
            var satis = await _context.Satis.FindAsync(satisId);
            if (satis != null)
            {
                satis.ToplamTutar = await _context.SatisDetays
                    .Where(sd => sd.SatisId == satisId)
                    .SumAsync(sd => sd.Adet * sd.BirimFiyat);
                await _context.SaveChangesAsync();
            }
        }

        private IActionResult Donus(string? returnUrl, int? satisId)
        {
            if (returnUrl == "SatisDetay" && satisId.HasValue)
                return RedirectToAction("Detay", "Satis", new { id = satisId.Value });
            return RedirectToAction(nameof(Index));
        }

        private async Task FormVerileriniYukleAsync(int? seciliIlacId = null)
        {
            ViewBag.Satislar = await _context.Satis
                .AsNoTracking()
                .OrderByDescending(s => s.SatisId)
                .Take(100)
                .ToListAsync();

            ViewBag.Ilaclar = await _context.Ilacs
                .AsNoTracking()
                .Where(i => i.StokMiktari > 0 || (seciliIlacId.HasValue && i.IlacId == seciliIlacId.Value))
                .OrderBy(i => i.Ad)
                .ToListAsync();
        }
    }
}
