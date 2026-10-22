SELECT yil, ay, SUM(tutar) AS aylik_ciro
FROM (
    SELECT YEAR(s.tarih) AS yil, MONTH(s.tarih) AS ay, s.toplam_tutar AS tutar
    FROM satis s
    UNION ALL
    SELECT YEAR(m.tarih), MONTH(m.tarih), m.muayene_ucreti
    FROM muayene m
    UNION ALL
    SELECT YEAR(m.tarih), MONTH(m.tarih), mi.ucret
    FROM muayene_ilac mi
    JOIN muayene m ON m.muayene_id = mi.muayene_id
) AS gelirler
GROUP BY yil, ay
ORDER BY yil, ay;