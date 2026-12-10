using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace VeterinerKlinikWeb.Controllers
{
    public class MuayeneController : Controller
    {
        private readonly string _connStr;
        public MuayeneController(IConfiguration config) => _connStr = config.GetConnectionString("VeterinerDbBaglanti");

        public IActionResult Index()
        {
            DataTable koyler = new DataTable(), hayvanlar = new DataTable(), ilaclar = new DataTable(), muayeneler = new DataTable();
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                new SqlDataAdapter("SELECT koy_id, koy_adi, ilce FROM koy", conn).Fill(koyler);
                new SqlDataAdapter(@"SELECT h.hayvan_id, h.tur, h.kupe_no, hs.ad_soyad AS sahip 
                                     FROM hayvan h JOIN hayvan_sahibi hs ON h.sahib_id = hs.sahib_id", conn).Fill(hayvanlar);
                new SqlDataAdapter("SELECT ilac_id, ad, satis_fiyati, stok_miktari FROM ilac WHERE stok_miktari > 0", conn).Fill(ilaclar);
                new SqlDataAdapter(@"SELECT TOP 15 m.muayene_id, m.tarih, k.koy_adi, h.tur, h.kupe_no, hs.ad_soyad, m.teshis, m.muayene_ucreti,
                                     ISNULL((SELECT SUM(ucret) FROM muayene_ilac WHERE muayene_id = m.muayene_id), 0) AS ilac_tutari
                                     FROM muayene m
                                     JOIN koy k ON m.koy_id = k.koy_id
                                     JOIN hayvan h ON m.hayvan_id = h.hayvan_id
                                     JOIN hayvan_sahibi hs ON h.sahib_id = hs.sahib_id
                                     ORDER BY m.muayene_id DESC", conn).Fill(muayeneler);
            }
            ViewBag.Koyler = koyler;
            ViewBag.Hayvanlar = hayvanlar;
            ViewBag.Ilaclar = ilaclar;
            return View(muayeneler);
        }

        [HttpPost]
        public IActionResult Kaydet(int koy_id, int hayvan_id, string teshis, decimal muayene_ucreti, int? ilac_id, int adet = 1)
        {
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("INSERT INTO muayene (tarih, koy_id, hayvan_id, teshis, muayene_ucreti) OUTPUT INSERTED.muayene_id VALUES (GETDATE(), @koy, @hayvan, @teshis, @ucret)", conn);
                cmd.Parameters.AddWithValue("@koy", koy_id);
                cmd.Parameters.AddWithValue("@hayvan", hayvan_id);
                cmd.Parameters.AddWithValue("@teshis", teshis);
                cmd.Parameters.AddWithValue("@ucret", muayene_ucreti);
                int muayeneId = (int)cmd.ExecuteScalar();

                if (ilac_id.HasValue && ilac_id.Value > 0)
                {
                    SqlCommand fCmd = new SqlCommand("SELECT satis_fiyati FROM ilac WHERE ilac_id = @id", conn);
                    fCmd.Parameters.AddWithValue("@id", ilac_id.Value);
                    decimal birimFiyat = Convert.ToDecimal(fCmd.ExecuteScalar());

                    SqlCommand miCmd = new SqlCommand("INSERT INTO muayene_ilac (muayene_id, ilac_id, adet, ucret) VALUES (@mid, @iid, @adet, @ucret)", conn);
                    miCmd.Parameters.AddWithValue("@mid", muayeneId);
                    miCmd.Parameters.AddWithValue("@iid", ilac_id.Value);
                    miCmd.Parameters.AddWithValue("@adet", adet);
                    miCmd.Parameters.AddWithValue("@ucret", birimFiyat * adet);
                    miCmd.ExecuteNonQuery();

                    SqlCommand sCmd = new SqlCommand("UPDATE ilac SET stok_miktari = stok_miktari - @adet WHERE ilac_id = @iid", conn);
                    sCmd.Parameters.AddWithValue("@adet", adet);
                    sCmd.Parameters.AddWithValue("@iid", ilac_id.Value);
                    sCmd.ExecuteNonQuery();
                }
            }
            return RedirectToAction("Index");
        }
    }
}