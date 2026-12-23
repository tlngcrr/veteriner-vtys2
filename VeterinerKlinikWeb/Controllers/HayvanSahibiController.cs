using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinikWeb.Models;

namespace VeterinerKlinikWeb.Controllers
{
    public class HayvanSahibiController : Controller
    {
        private readonly Db89425Context _context;

        public HayvanSahibiController(Db89425Context context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? arama)
        {
            ViewBag.Koyler = await _context.Koys
                .AsNoTracking()
                .OrderBy(k => k.KoyAdi)
                .ToListAsync();

            var query = _context.HayvanSahibis
                .AsNoTracking()
                .Include(hs => hs.Koy)
                .Include(hs => hs.Hayvans)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(arama))
            {
                var term = arama.Trim();
                query = query.Where(hs =>
                    hs.AdSoyad.Contains(term) ||
                    (hs.Telefon != null && hs.Telefon.Contains(term)) ||
                    (hs.Koy != null && hs.Koy.KoyAdi.Contains(term)));
            }

            var sahipler = await query.OrderByDescending(hs => hs.SahibId).ToListAsync();
            ViewBag.Arama = arama;
            return View(sahipler);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ekle(HayvanSahibi model)
        {
            if (string.IsNullOrWhiteSpace(model.AdSoyad))
            {
                TempData["Hata"] = "Ad Soyad alanı boş bırakılamaz.";
                return RedirectToAction(nameof(Index));
            }

            model.AdSoyad = model.AdSoyad.Trim();
            model.Telefon = string.IsNullOrWhiteSpace(model.Telefon) ? null : model.Telefon.Trim();

            _context.HayvanSahibis.Add(model);
            await _context.SaveChangesAsync();
            TempData["Basari"] = "Hayvan sahibi başarıyla eklendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Duzenle(int id)
        {
            var sahip = await _context.HayvanSahibis.FindAsync(id);
            if (sahip == null)
            {
                TempData["Hata"] = "Düzenlenecek hayvan sahibi bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Koyler = await _context.Koys
                .AsNoTracking()
                .OrderBy(k => k.KoyAdi)
                .ToListAsync();

            return View(sahip);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Duzenle(int id, HayvanSahibi model)
        {
            if (id != model.SahibId)
                return NotFound();

            var mevcut = await _context.HayvanSahibis.FindAsync(id);
            if (mevcut == null)
            {
                TempData["Hata"] = "Güncellenecek hayvan sahibi bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            if (string.IsNullOrWhiteSpace(model.AdSoyad))
            {
                ViewBag.Hata = "Ad Soyad alanı boş bırakılamaz.";
                ViewBag.Koyler = await _context.Koys.AsNoTracking().OrderBy(k => k.KoyAdi).ToListAsync();
                return View(model);
            }

            mevcut.AdSoyad = model.AdSoyad.Trim();
            mevcut.Telefon = string.IsNullOrWhiteSpace(model.Telefon) ? null : model.Telefon.Trim();
            mevcut.KoyId = model.KoyId;

            await _context.SaveChangesAsync();
            TempData["Basari"] = "Hayvan sahibi bilgileri güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Sil(int id)
        {
            var sahip = await _context.HayvanSahibis.FindAsync(id);
            if (sahip == null)
            {
                TempData["Hata"] = "Silinecek hayvan sahibi bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                _context.HayvanSahibis.Remove(sahip);
                await _context.SaveChangesAsync();
                TempData["Basari"] = "Hayvan sahibi başarıyla silindi.";
            }
            catch (DbUpdateException)
            {
                TempData["Hata"] = "Bu kişiye kayıtlı hayvan bulunduğu için silinemez (FK bütünlük kuralı).";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
