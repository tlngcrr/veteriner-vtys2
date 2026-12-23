using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinikWeb.Models;

namespace VeterinerKlinikWeb.Controllers
{
    public class AccountController : Controller
    {
        private readonly Db89425Context _context;

        public AccountController(Db89425Context context)
        {
            _context = context;
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }

            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string? kullaniciAdi, string? sifre, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            kullaniciAdi = kullaniciAdi?.Trim();

            if (string.IsNullOrWhiteSpace(kullaniciAdi) || string.IsNullOrEmpty(sifre))
            {
                ViewBag.Hata = "Lütfen kullanıcı adı ve şifre giriniz.";
                ViewBag.KullaniciAdi = kullaniciAdi;
                return View();
            }

            var admin = await _context.Admins
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.KullaniciAdi == kullaniciAdi);

            if (admin == null || !VerifyPassword(sifre, admin.Salt, admin.SifreHash))
            {
                ViewBag.Hata = "Kullanıcı adı veya şifre hatalı.";
                ViewBag.KullaniciAdi = kullaniciAdi;
                return View();
            }

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, admin.Id.ToString()),
                new(ClaimTypes.Name, admin.KullaniciAdi),
                new(ClaimTypes.Role, "Admin")
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = false,
                ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8)
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                authProperties);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Account");
        }

        private static bool VerifyPassword(string sifre, Guid salt, byte[] storedHash)
        {
            if (storedHash == null || storedHash.Length == 0)
            {
                return false;
            }

            // SQL Server HASHBYTES('SHA2_512', sifre + CAST(Salt AS NVARCHAR(36)))
            // NVARCHAR UTF-16LE kodlaması ve büyük harf GUID kullanır.
            var combined = sifre + salt.ToString().ToUpperInvariant();
            var computedHash = SHA512.HashData(Encoding.Unicode.GetBytes(combined));

            return CryptographicOperations.FixedTimeEquals(computedHash, storedHash);
        }
    }
}
