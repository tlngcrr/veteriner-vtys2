using Microsoft.AspNetCore.Mvc;

namespace VeterinerKlinikWeb.Controllers
{
    public class AccountController : Controller
    {
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string kullaniciAdi, string sifre, string rol)
        {
            if (!string.IsNullOrEmpty(kullaniciAdi) && !string.IsNullOrEmpty(sifre))
            {
                return RedirectToAction("Index", "Home");
            }
            ViewBag.Hata = "Lütfen kullanıcı adı ve şifre giriniz.";
            return View();
        }
    }
}