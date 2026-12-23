using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinikWeb.Models;

namespace VeterinerKlinikWeb.Controllers
{
    public class IlacController : Controller
    {
        private readonly Db89425Context _context;

        public IlacController(Db89425Context context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? arama)
        {
            var query = _context.Ilacs.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(arama))
            {
                var term = arama.Trim();
                query = query.Where(i => i.Ad.Contains(term) || (i.Barkod != null && i.Barkod.Contains(term)));
            }

            var ilaclar = await query.OrderByDescending(i => i.IlacId).ToListAsync();
            ViewBag.Arama = arama;
            return View(ilaclar);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ekle(Ilac model)
        {
            if (string.IsNullOrWhiteSpace(model.Ad))
            {
                TempData["Hata"] = "İlaç adı boş bırakılamaz.";
                return RedirectToAction(nameof(Index));
            }

            if (model.KritikStok == null)
                model.KritikStok = 5;

            if (!string.IsNullOrWhiteSpace(model.Barkod))
            {
                model.Barkod = model.Barkod.Trim();
                var mevcutBarkod = await _context.Ilacs.AnyAsync(i => i.Barkod == model.Barkod);
                if (mevcutBarkod)
                {
                    TempData["Hata"] = "Bu barkod numarası ile kayıtlı bir ilaç zaten mevcut.";
                    return RedirectToAction(nameof(Index));
                }
            }

            try
            {
                model.Ad = model.Ad.Trim();
                model.Kategori = string.IsNullOrWhiteSpace(model.Kategori) ? null : model.Kategori.Trim();
                _context.Ilacs.Add(model);
                await _context.SaveChangesAsync();
                TempData["Basari"] = "İlaç başarıyla eklendi.";
            }
            catch (DbUpdateException)
            {
                TempData["Hata"] = "İlaç kaydedilirken bir veritabanı hatası oluştu (barkod benzersiz olmalıdır).";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Duzenle(int id)
        {
            var ilac = await _context.Ilacs.FindAsync(id);
            if (ilac == null)
            {
                TempData["Hata"] = "Düzenlenecek ilaç bulunamadı.";
                return RedirectToAction(nameof(Index));
            }
            return View(ilac);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Duzenle(int id, Ilac model)
        {
            if (id != model.IlacId)
                return NotFound();

            var mevcut = await _context.Ilacs.FindAsync(id);
            if (mevcut == null)
            {
                TempData["Hata"] = "Güncellenecek ilaç bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            if (string.IsNullOrWhiteSpace(model.Ad))
            {
                ViewBag.Hata = "İlaç adı boş bırakılamaz.";
                return View(model);
            }

            var barkod = string.IsNullOrWhiteSpace(model.Barkod) ? null : model.Barkod.Trim();
            if (barkod != null && await _context.Ilacs.AnyAsync(i => i.Barkod == barkod && i.IlacId != id))
            {
                ViewBag.Hata = "Bu barkod numarası başka bir ilaçta kullanılıyor.";
                return View(model);
            }

            try
            {
                mevcut.Ad = model.Ad.Trim();
                mevcut.Barkod = barkod;
                mevcut.Kategori = string.IsNullOrWhiteSpace(model.Kategori) ? null : model.Kategori.Trim();
                mevcut.AlisFiyati = model.AlisFiyati;
                mevcut.SatisFiyati = model.SatisFiyati;
                mevcut.StokMiktari = model.StokMiktari;
                mevcut.KritikStok = model.KritikStok ?? 5;
                mevcut.SonKullanmaTarihi = model.SonKullanmaTarihi;

                await _context.SaveChangesAsync();
                TempData["Basari"] = "İlaç bilgileri güncellendi.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                ViewBag.Hata = "İlaç güncellenirken bir veritabanı hatası oluştu.";
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> StokArtir(int ilacId, int eklenecekAdet)
        {
            if (eklenecekAdet <= 0)
            {
                TempData["Hata"] = "Eklenecek stok adedi 0'dan büyük olmalıdır.";
                return RedirectToAction(nameof(Index));
            }

            var ilac = await _context.Ilacs.FindAsync(ilacId);
            if (ilac == null)
            {
                TempData["Hata"] = "İlaç bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            ilac.StokMiktari += eklenecekAdet;
            await _context.SaveChangesAsync();
            TempData["Basari"] = $"{ilac.Ad} stoğuna {eklenecekAdet} adet eklendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Sil(int ilacId)
        {
            var ilac = await _context.Ilacs.FindAsync(ilacId);
            if (ilac == null)
            {
                TempData["Hata"] = "Silinecek ilaç bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                _context.Ilacs.Remove(ilac);
                await _context.SaveChangesAsync();
                TempData["Basari"] = "İlaç başarıyla silindi.";
            }
            catch (DbUpdateException)
            {
                TempData["Hata"] = "Bu ilaca ait geçmiş satış veya muayene kaydı bulunduğu için silinemez (FK bütünlük kuralı).";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
