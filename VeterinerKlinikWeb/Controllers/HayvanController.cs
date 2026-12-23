using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinikWeb.Models;

namespace VeterinerKlinikWeb.Controllers
{
    public class HayvanController : Controller
    {
        private readonly Db89425Context _context;

        public HayvanController(Db89425Context context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? arama)
        {
            ViewBag.Sahipler = await _context.HayvanSahibis
                .AsNoTracking()
                .Include(hs => hs.Koy)
                .OrderBy(hs => hs.AdSoyad)
                .ToListAsync();

            var query = _context.Hayvans
                .AsNoTracking()
                .Include(h => h.Sahib)
                    .ThenInclude(s => s!.Koy)
                .Include(h => h.Muayenes)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(arama))
            {
                var term = arama.Trim();
                query = query.Where(h =>
                    h.Tur.Contains(term) ||
                    (h.KupeNo != null && h.KupeNo.Contains(term)) ||
                    (h.Sahib != null && h.Sahib.AdSoyad.Contains(term)));
            }

            var hayvanlar = await query.OrderByDescending(h => h.HayvanId).ToListAsync();
            ViewBag.Arama = arama;
            return View(hayvanlar);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ekle(Hayvan model)
        {
            if (string.IsNullOrWhiteSpace(model.Tur))
            {
                TempData["Hata"] = "Hayvan türü boş bırakılamaz.";
                return RedirectToAction(nameof(Index));
            }

            model.Tur = model.Tur.Trim();
            model.KupeNo = string.IsNullOrWhiteSpace(model.KupeNo) ? null : model.KupeNo.Trim();

            _context.Hayvans.Add(model);
            await _context.SaveChangesAsync();
            TempData["Basari"] = "Hayvan kaydı başarıyla eklendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Duzenle(int id)
        {
            var hayvan = await _context.Hayvans.FindAsync(id);
            if (hayvan == null)
            {
                TempData["Hata"] = "Düzenlenecek hayvan bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Sahipler = await _context.HayvanSahibis
                .AsNoTracking()
                .Include(hs => hs.Koy)
                .OrderBy(hs => hs.AdSoyad)
                .ToListAsync();

            return View(hayvan);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Duzenle(int id, Hayvan model)
        {
            if (id != model.HayvanId)
                return NotFound();

            var mevcut = await _context.Hayvans.FindAsync(id);
            if (mevcut == null)
            {
                TempData["Hata"] = "Güncellenecek hayvan bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            if (string.IsNullOrWhiteSpace(model.Tur))
            {
                ViewBag.Hata = "Hayvan türü boş bırakılamaz.";
                ViewBag.Sahipler = await _context.HayvanSahibis
                    .AsNoTracking()
                    .Include(hs => hs.Koy)
                    .OrderBy(hs => hs.AdSoyad)
                    .ToListAsync();
                return View(model);
            }

            mevcut.Tur = model.Tur.Trim();
            mevcut.KupeNo = string.IsNullOrWhiteSpace(model.KupeNo) ? null : model.KupeNo.Trim();
            mevcut.SahibId = model.SahibId;

            await _context.SaveChangesAsync();
            TempData["Basari"] = "Hayvan bilgileri güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Sil(int id)
        {
            var hayvan = await _context.Hayvans.FindAsync(id);
            if (hayvan == null)
            {
                TempData["Hata"] = "Silinecek hayvan bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                _context.Hayvans.Remove(hayvan);
                await _context.SaveChangesAsync();
                TempData["Basari"] = "Hayvan kaydı başarıyla silindi.";
            }
            catch (DbUpdateException)
            {
                TempData["Hata"] = "Bu hayvana ait muayene kaydı bulunduğu için silinemez (FK bütünlük kuralı).";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
