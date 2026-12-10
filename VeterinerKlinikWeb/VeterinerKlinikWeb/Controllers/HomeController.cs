using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace VeterinerKlinikWeb.Controllers
{
    public class HomeController : Controller
    {
        private readonly string _connStr;

        public HomeController(IConfiguration config)
        {
            _connStr = config.GetConnectionString("VeterinerDbBaglanti");
        }

        public IActionResult Index()
        {
            DataTable kritikIlaclar = new DataTable();
            int toplamIlac = 0, kritikSayi = 0, toplamMuayene = 0;

            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                conn.Open();

                toplamIlac = (int)new SqlCommand("SELECT COUNT(*) FROM ilac", conn).ExecuteScalar();
                kritikSayi = (int)new SqlCommand("SELECT COUNT(*) FROM ilac WHERE stok_miktari <= kritik_stok", conn).ExecuteScalar();
                toplamMuayene = (int)new SqlCommand("SELECT COUNT(*) FROM muayene", conn).ExecuteScalar();

                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT ad, barkod, kategori, stok_miktari, kritik_stok, son_kullanma_tarihi FROM ilac WHERE stok_miktari <= kritik_stok", conn);
                da.Fill(kritikIlaclar);
            }

            ViewBag.ToplamIlac = toplamIlac;
            ViewBag.KritikSayi = kritikSayi;
            ViewBag.ToplamMuayene = toplamMuayene;

            return View(kritikIlaclar);
        }
    }
}