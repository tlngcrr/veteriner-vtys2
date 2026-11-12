USE VeterinerDB;
GO

-- Köyler
INSERT INTO koy (koy_adi) VALUES ('Omcalı'), ('Tepe'), ('Çaylar'), ('Yılanlı');

-- Hayvan Sahipleri
INSERT INTO hayvan_sahibi (ad_soyad, telefon, koy_id) VALUES 
('Ahmet Yılmaz', '05321112233', 1),
('Mehmet Demir', '05332223344', 2),
('Ali Kaya', '05353334455', 1);

-- Hayvanlar
INSERT INTO hayvan (tur, kupe_no, sahib_id) VALUES 
('Sığır', 'TR490001', 1),
('Koyun', 'TR490002', 2),
('Sığır', 'TR490003', 3);

-- Ýlaçlar
INSERT INTO ilac (ad, barkod, kategori, alis_fiyati, satis_fiyati, stok_miktari, kritik_stok, son_kullanma_tarihi) VALUES 
('Penisilin Enjeksiyon', '869000111', 'Antibiyotik', 150.00, 250.00, 3, 10, '2027-05-01'), -- Kritik stokta
('Vitamin Complex 100ml', '869000222', 'Vitamin', 80.00, 140.00, 4, 5, '2026-12-01'),   -- Kritik stokta
('Parazit Damlası', '869000333', 'Antiparaziter', 60.00, 100.00, 25, 5, '2028-01-01'),
('Ağrı Kesici Sprey', '869000444', 'Ağrı Kesici', 45.00, 80.00, 2, 5, '2027-09-01');     -- Kritik stokta

-- Satýþlar (Ekim 2026 için)
INSERT INTO satis (tarih, toplam_tutar) VALUES 
('2026-10-10 10:30:00', 390.00),
('2026-10-15 14:15:00', 200.00);

-- Satýþ Detaylarý
INSERT INTO satis_detay (satis_id, ilac_id, adet, birim_fiyat) VALUES 
(1, 1, 1, 250.00),
(1, 2, 1, 140.00),
(2, 3, 2, 100.00);

-- Muayeneler
INSERT INTO muayene (tarih, koy_id, hayvan_id, teshis, muayene_ucreti) VALUES 
('2026-10-12 11:00:00', 1, 1, 'Þap Hastalığı', 500.00),
('2026-10-14 15:30:00', 2, 2, 'Mantar Enfeksiyonu', 350.00),
('2026-10-18 09:45:00', 1, 3, 'Þap Hastalığı', 500.00);

-- Muayenede Kullanýlan Ýlaçlar
INSERT INTO muayene_ilac (muayene_id, ilac_id, adet, ucret) VALUES 
(1, 1, 2, 500.00),
(2, 2, 1, 140.00),
(3, 1, 1, 250.00);
GO
