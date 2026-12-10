using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace VeterinerKlinikWeb.Controllers
{
    public class RaporController : Controller
    {
        private readonly string _connStr;
        public RaporController(IConfiguration config) => _connStr = config.GetConnectionString("VeterinerDbBaglanti");

        public IActionResult Index()
        {
            DataTable aylikCiro = new DataTable(), koyGelir = new DataTable(), cokSatilan = new DataTable();
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                new SqlDataAdapter(@"SELECT yil, ay, SUM(tutar) AS toplam_ciro FROM (
                                        SELECT YEAR(tarih) yil, MONTH(tarih) ay, toplam_tutar tutar FROM satis
                                        UNION ALL
                                        SELECT YEAR(tarih), MONTH(tarih), muayene_ucreti FROM muayene
                                        UNION ALL
                                        SELECT YEAR(m.tarih), MONTH(m.tarih), mi.ucret FROM muayene_ilac mi JOIN muayene m ON m.muayene_id = mi.muayene_id
                                     ) t GROUP BY yil, ay ORDER BY yil DESC, ay DESC", conn).Fill(aylikCiro);

                new SqlDataAdapter(@"SELECT k.koy_adi, COUNT(m.muayene_id) AS muayene_sayisi, ISNULL(SUM(m.muayene_ucreti), 0) AS toplam_gelir
                                     FROM koy k LEFT JOIN muayene m ON k.koy_id = m.koy_id
                                     GROUP BY k.koy_adi ORDER BY toplam_gelir DESC", conn).Fill(koyGelir);

                new SqlDataAdapter(@"SELECT TOP 5 i.ad, SUM(sd.adet) AS satilan_adet, SUM(sd.adet * sd.birim_fiyat) AS ciro
                                     FROM satis_detay sd JOIN ilac i ON sd.ilac_id = i.ilac_id
                                     GROUP BY i.ad ORDER BY satilan_adet DESC", conn).Fill(cokSatilan);
            }
            ViewBag.AylikCiro = aylikCiro;
            ViewBag.KoyGelir = koyGelir;
            ViewBag.CokSatilan = cokSatilan;
            return View();
        }
    }
}