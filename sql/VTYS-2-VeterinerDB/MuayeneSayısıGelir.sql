SELECT k.koy_adi,
       COUNT(m.muayene_id) AS muayene_sayisi,
       ISNULL(SUM(m.muayene_ucreti), 0) AS toplam_muayene_geliri
FROM koy k
LEFT JOIN muayene m ON m.koy_id = k.koy_id
GROUP BY k.koy_adi
ORDER BY muayene_sayisi DESC;