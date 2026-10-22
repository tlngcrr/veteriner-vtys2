SELECT h.tur, m.teshis, COUNT(*) AS vaka_sayisi 
FROM muayene m
JOIN hayvan h ON h.hayvan_id = m.hayvan_id 
GROUP BY h.tur, m.teshis
HAVING COUNT(*) >= 2
ORDER BY vaka_sayisi DESC;