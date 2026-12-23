using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinikWeb.Models;

namespace VeterinerKlinikWeb.Controllers
{
    public class HomeController : Controller
    {
        private readonly Db89425Context _context;

        public HomeController(Db89425Context context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var toplamIlac = await _context.Ilacs.CountAsync();
            var kritikIlaclar = await _context.Ilacs
                .AsNoTracking()
                .Where(i => i.StokMiktari <= (i.KritikStok ?? 5))
                .OrderBy(i => i.StokMiktari)
                .ToListAsync();
            var toplamMuayene = await _context.Muayenes.CountAsync();

            ViewBag.ToplamIlac = toplamIlac;
            ViewBag.KritikSayi = kritikIlaclar.Count;
            ViewBag.ToplamMuayene = toplamMuayene;

            return View(kritikIlaclar);
        }
    }
}
