using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinikWeb.Models;

namespace VeterinerKlinikWeb.Controllers
{
    public class KoyController : Controller
    {
        private readonly Db89425Context _context;

        public KoyController(Db89425Context context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? arama)
        {
            var query = _context.Koys
                .AsNoTracking()
                .Include(k => k.HayvanSahibis)
                .Include(k => k.Muayenes)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(arama))
            {
                var term = arama.Trim();
                query = query.Where(k =>
                    k.KoyAdi.Contains(term) ||
                    (k.Ilce != null && k.Ilce.Contains(term)) ||
                    (k.Il != null && k.Il.Contains(term)));
            }

            var koyler = await query.OrderByDescending(k => k.KoyId).ToListAsync();
            ViewBag.Arama = arama;
            return View(koyler);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ekle(Koy model)
        {
            if (string.IsNullOrWhiteSpace(model.KoyAdi))
            {
                TempData["Hata"] = "Köy adı boş bırakılamaz.";
                return RedirectToAction(nameof(Index));
            }

            model.KoyAdi = model.KoyAdi.Trim();
            model.Ilce = string.IsNullOrWhiteSpace(model.Ilce) ? null : model.Ilce.Trim();
            model.Il = string.IsNullOrWhiteSpace(model.Il) ? null : model.Il.Trim();
            model.Kapino = string.IsNullOrWhiteSpace(model.Kapino) ? null : model.Kapino.Trim();

            _context.Koys.Add(model);
            await _context.SaveChangesAsync();
            TempData["Basari"] = "Köy başarıyla eklendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Duzenle(int id)
        {
            var koy = await _context.Koys.FindAsync(id);
            if (koy == null)
            {
                TempData["Hata"] = "Düzenlenecek köy bulunamadı.";
                return RedirectToAction(nameof(Index));
            }
            return View(koy);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Duzenle(int id, Koy model)
        {
            if (id != model.KoyId)
                return NotFound();

            var mevcut = await _context.Koys.FindAsync(id);
            if (mevcut == null)
            {
                TempData["Hata"] = "Güncellenecek köy bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            if (string.IsNullOrWhiteSpace(model.KoyAdi))
            {
                ViewBag.Hata = "Köy adı boş bırakılamaz.";
                return View(model);
            }

            mevcut.KoyAdi = model.KoyAdi.Trim();
            mevcut.Ilce = string.IsNullOrWhiteSpace(model.Ilce) ? null : model.Ilce.Trim();
            mevcut.Il = string.IsNullOrWhiteSpace(model.Il) ? null : model.Il.Trim();
            mevcut.Kapino = string.IsNullOrWhiteSpace(model.Kapino) ? null : model.Kapino.Trim();

            await _context.SaveChangesAsync();
            TempData["Basari"] = "Köy bilgileri güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Sil(int id)
        {
            var koy = await _context.Koys.FindAsync(id);
            if (koy == null)
            {
                TempData["Hata"] = "Silinecek köy bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                _context.Koys.Remove(koy);
                await _context.SaveChangesAsync();
                TempData["Basari"] = "Köy başarıyla silindi.";
            }
            catch (DbUpdateException)
            {
                TempData["Hata"] = "Bu köye bağlı hayvan sahibi veya muayene kaydı bulunduğu için silinemez (FK bütünlük kuralı).";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
