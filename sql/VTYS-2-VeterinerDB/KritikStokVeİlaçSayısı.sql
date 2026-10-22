-- Kritik seviyedeki ilaç listesi
SELECT ad, stok_miktari, kritik_stok 
FROM ilac
WHERE stok_miktari <= kritik_stok 
ORDER BY stok_miktari;

-- Kategori bazlý kritik ilaç sayýlarý
SELECT kategori, COUNT(*) AS kritik_ilac_sayisi 
FROM ilac
WHERE stok_miktari <= kritik_stok 
GROUP BY kategori;