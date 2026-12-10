using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace VeterinerKlinikWeb.Controllers
{
    public class SatisController : Controller
    {
        private readonly string _connStr;
        public SatisController(IConfiguration config) => _connStr = config.GetConnectionString("VeterinerDbBaglanti");

        public IActionResult Index()
        {
            DataTable ilaclar = new DataTable();
            DataTable sonSatislar = new DataTable();
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                new SqlDataAdapter("SELECT ilac_id, ad, barkod, satis_fiyati, stok_miktari FROM ilac WHERE stok_miktari > 0", conn).Fill(ilaclar);
                new SqlDataAdapter(@"SELECT TOP 10 s.satis_id, s.tarih, i.ad AS ilac_adi, sd.adet, sd.birim_fiyat, s.toplam_tutar 
                                     FROM satis s 
                                     JOIN satis_detay sd ON s.satis_id = sd.satis_id 
                                     JOIN ilac i ON sd.ilac_id = i.ilac_id 
                                     ORDER BY s.satis_id DESC", conn).Fill(sonSatislar);
            }
            ViewBag.Ilaclar = ilaclar;
            return View(sonSatislar);
        }

        [HttpPost]
        public IActionResult SatisYap(int ilac_id, int adet)
        {
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                conn.Open();
                SqlCommand fiyatCmd = new SqlCommand("SELECT satis_fiyati, stok_miktari FROM ilac WHERE ilac_id = @id", conn);
                fiyatCmd.Parameters.AddWithValue("@id", ilac_id);
                using var rdr = fiyatCmd.ExecuteReader();
                if (!rdr.Read()) return RedirectToAction("Index");

                decimal fiyat = Convert.ToDecimal(rdr["satis_fiyati"]);
                int stok = Convert.ToInt32(rdr["stok_miktari"]);
                rdr.Close();

                if (stok < adet)
                {
                    TempData["Hata"] = "Yetersiz stok! Mevcut stok: " + stok;
                    return RedirectToAction("Index");
                }

                decimal toplam = fiyat * adet;
                SqlCommand satisCmd = new SqlCommand("INSERT INTO satis (tarih, toplam_tutar) OUTPUT INSERTED.satis_id VALUES (GETDATE(), @tutar)", conn);
                satisCmd.Parameters.AddWithValue("@tutar", toplam);
                int yeniSatisId = (int)satisCmd.ExecuteScalar();

                SqlCommand detayCmd = new SqlCommand("INSERT INTO satis_detay (satis_id, ilac_id, adet, birim_fiyat) VALUES (@sid, @iid, @adet, @fiyat)", conn);
                detayCmd.Parameters.AddWithValue("@sid", yeniSatisId);
                detayCmd.Parameters.AddWithValue("@iid", ilac_id);
                detayCmd.Parameters.AddWithValue("@adet", adet);
                detayCmd.Parameters.AddWithValue("@fiyat", fiyat);
                detayCmd.ExecuteNonQuery();

                SqlCommand stokCmd = new SqlCommand("UPDATE ilac SET stok_miktari = stok_miktari - @adet WHERE ilac_id = @iid", conn);
                stokCmd.Parameters.AddWithValue("@adet", adet);
                stokCmd.Parameters.AddWithValue("@iid", ilac_id);
                stokCmd.ExecuteNonQuery();
            }
            TempData["Basari"] = "Satış tamamlandı ve stok otomatik düşüldü.";
            return RedirectToAction("Index");
        }
    }
}