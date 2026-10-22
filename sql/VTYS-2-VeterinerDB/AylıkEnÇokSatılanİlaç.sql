SELECT i.ad,
       SUM(sd.adet) AS toplam_adet,
       SUM(sd.adet * sd.birim_fiyat) AS toplam_ciro
FROM satis_detay sd
JOIN satis s ON s.satis_id = sd.satis_id
JOIN ilac i ON i.ilac_id = sd.ilac_id
WHERE YEAR(s.tarih) = 2026 AND MONTH(s.tarih) = 10 
GROUP BY i.ad
ORDER BY toplam_adet DESC;