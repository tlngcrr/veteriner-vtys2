using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace VeterinerKlinikWeb.Controllers
{
    public class IlacController : Controller
    {
        private readonly string _connStr;
        public IlacController(IConfiguration config) => _connStr = config.GetConnectionString("VeterinerDbBaglanti");

        public IActionResult Index(string arama)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                string sql = "SELECT * FROM ilac";
                if (!string.IsNullOrEmpty(arama))
                    sql += " WHERE ad LIKE @arama OR barkod LIKE @arama";
                sql += " ORDER BY ilac_id DESC";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                if (!string.IsNullOrEmpty(arama))
                    da.SelectCommand.Parameters.AddWithValue("@arama", "%" + arama + "%");
                da.Fill(dt);
            }
            ViewBag.Arama = arama;
            return View(dt);
        }

        [HttpPost]
        public IActionResult Ekle(string ad, string barkod, string kategori, decimal alis_fiyati, decimal satis_fiyati, int stok_miktari, int kritik_stok, DateTime son_kullanma_tarihi)
        {
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                conn.Open();
                string sql = @"INSERT INTO ilac (ad, barkod, kategori, alis_fiyati, satis_fiyati, stok_miktari, kritik_stok, son_kullanma_tarihi) 
                               VALUES (@ad, @barkod, @kat, @alis, @satis, @stok, @kritik, @skt)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@ad", ad);
                cmd.Parameters.AddWithValue("@barkod", barkod);
                cmd.Parameters.AddWithValue("@kat", (object)kategori ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@alis", alis_fiyati);
                cmd.Parameters.AddWithValue("@satis", satis_fiyati);
                cmd.Parameters.AddWithValue("@stok", stok_miktari);
                cmd.Parameters.AddWithValue("@kritik", kritik_stok);
                cmd.Parameters.AddWithValue("@skt", son_kullanma_tarihi);
                cmd.ExecuteNonQuery();
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult StokArtir(int ilac_id, int eklenecek_adet)
        {
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("UPDATE ilac SET stok_miktari = stok_miktari + @adet WHERE ilac_id = @id", conn);
                cmd.Parameters.AddWithValue("@adet", eklenecek_adet);
                cmd.Parameters.AddWithValue("@id", ilac_id);
                cmd.ExecuteNonQuery();
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Sil(int ilac_id)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connStr))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("DELETE FROM ilac WHERE ilac_id = @id", conn);
                    cmd.Parameters.AddWithValue("@id", ilac_id);
                    cmd.ExecuteNonQuery();
                }
            }
            catch
            {
                TempData["Hata"] = "Bu ilaca ait geçmiş satış veya muayene kaydı bulunduğu için silinemez (FK Bütünlük Kuralı).";
            }
            return RedirectToAction("Index");
        }
    }
}