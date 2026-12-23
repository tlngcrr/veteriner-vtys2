using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinikWeb.Models;

namespace VeterinerKlinikWeb.Controllers
{
    public class MuayeneIlacController : Controller
    {
        private readonly Db89425Context _context;

        public MuayeneIlacController(Db89425Context context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int? muayeneId)
        {
            await FormVerileriniYukleAsync();

            var query = _context.MuayeneIlacs
                .AsNoTracking()
                .Include(mi => mi.Ilac)
                .Include(mi => mi.Muayene)
                    .ThenInclude(m => m!.Koy)
                .Include(mi => mi.Muayene)
                    .ThenInclude(m => m!.Hayvan)
                .AsQueryable();

            if (muayeneId.HasValue)
            {
                query = query.Where(mi => mi.MuayeneId == muayeneId.Value);
            }

            var liste = await query.OrderByDescending(mi => mi.MuayeneIlacId).ToListAsync();
            ViewBag.SeciliMuayeneId = muayeneId;
            return View(liste);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ekle(int muayeneId, int ilacId, int adet, decimal? ucret, string? returnUrl)
        {
            if (adet <= 0)
            {
                TempData["Hata"] = "İlaç adedi en az 1 olmalıdır.";
                return Donus(returnUrl, muayeneId);
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var muayene = await _context.Muayenes.FindAsync(muayeneId);
                var ilac = await _context.Ilacs.FindAsync(ilacId);

                if (muayene == null || ilac == null)
                {
                    TempData["Hata"] = "Geçerli bir muayene ve ilaç seçilmelidir.";
                    return Donus(returnUrl, muayeneId);
                }

                if (ilac.StokMiktari < adet)
                {
                    TempData["Hata"] = $"Yetersiz stok! Mevcut stok: {ilac.StokMiktari}";
                    return Donus(returnUrl, muayeneId);
                }

                var hesaplananUcret = ucret.HasValue && ucret.Value >= 0
                    ? ucret.Value
                    : (ilac.SatisFiyati ?? 0m) * adet;

                var kayit = new MuayeneIlac
                {
                    MuayeneId = muayeneId,
                    IlacId = ilacId,
                    Adet = adet,
                    Ucret = hesaplananUcret
                };

                _context.MuayeneIlacs.Add(kayit);
                ilac.StokMiktari -= adet;

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                TempData["Basari"] = "Muayeneye ilaç eklendi ve stok düşüldü.";
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                TempData["Hata"] = "İlaç eklenirken bir hata oluştu.";
            }

            return Donus(returnUrl, muayeneId);
        }

        [HttpGet]
        public async Task<IActionResult> Duzenle(int id)
        {
            var kayit = await _context.MuayeneIlacs
                .Include(mi => mi.Ilac)
                .Include(mi => mi.Muayene)
                .FirstOrDefaultAsync(mi => mi.MuayeneIlacId == id);

            if (kayit == null)
            {
                TempData["Hata"] = "Düzenlenecek kayıt bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            await FormVerileriniYukleAsync(kayit.IlacId);
            return View(kayit);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Duzenle(int id, MuayeneIlac model)
        {
            if (id != model.MuayeneIlacId)
                return NotFound();

            if (model.Adet <= 0)
            {
                ViewBag.Hata = "İlaç adedi en az 1 olmalıdır.";
                await FormVerileriniYukleAsync(model.IlacId);
                return View(model);
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var mevcut = await _context.MuayeneIlacs.FindAsync(id);
                if (mevcut == null)
                {
                    TempData["Hata"] = "Güncellenecek kayıt bulunamadı.";
                    return RedirectToAction(nameof(Index));
                }

                // Eski ilacın stoğunu iade et
                if (mevcut.IlacId.HasValue)
                {
                    var eskiIlac = await _context.Ilacs.FindAsync(mevcut.IlacId.Value);
                    if (eskiIlac != null)
                        eskiIlac.StokMiktari += mevcut.Adet;
                }

                // Yeni ilacın stoğunu kontrol et ve düş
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

                mevcut.MuayeneId = model.MuayeneId;
                mevcut.IlacId = model.IlacId;
                mevcut.Adet = model.Adet;
                mevcut.Ucret = model.Ucret;

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                TempData["Basari"] = "Muayene ilaç kaydı ve stok güncellendi.";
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
                var kayit = await _context.MuayeneIlacs.FindAsync(id);
                if (kayit == null)
                {
                    TempData["Hata"] = "Silinecek kayıt bulunamadı.";
                    return Donus(returnUrl, null);
                }

                var muayeneId = kayit.MuayeneId;
                if (kayit.IlacId.HasValue)
                {
                    var ilac = await _context.Ilacs.FindAsync(kayit.IlacId.Value);
                    if (ilac != null)
                        ilac.StokMiktari += kayit.Adet;
                }

                _context.MuayeneIlacs.Remove(kayit);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                TempData["Basari"] = "Reçete ilacı silindi ve stok iade edildi.";
                return Donus(returnUrl, muayeneId);
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                TempData["Hata"] = "Silme işlemi sırasında bir hata oluştu.";
                return Donus(returnUrl, null);
            }
        }

        private IActionResult Donus(string? returnUrl, int? muayeneId)
        {
            if (returnUrl == "MuayeneDetay" && muayeneId.HasValue)
                return RedirectToAction("Detay", "Muayene", new { id = muayeneId.Value });
            return RedirectToAction(nameof(Index));
        }

        private async Task FormVerileriniYukleAsync(int? seciliIlacId = null)
        {
            ViewBag.Muayeneler = await _context.Muayenes
                .AsNoTracking()
                .Include(m => m.Koy)
                .Include(m => m.Hayvan)
                .OrderByDescending(m => m.MuayeneId)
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
