USE VeterinerDB;
GO

-- 1. Koy Tablosu
ALTER TABLE koy ALTER COLUMN koy_adi NVARCHAR(100) NOT NULL;

-- 2. Hayvan Sahibi Tablosu
ALTER TABLE hayvan_sahibi ALTER COLUMN ad_soyad NVARCHAR(100) NOT NULL;
ALTER TABLE hayvan_sahibi ALTER COLUMN telefon NVARCHAR(15) NULL;

-- 3. Hayvan Tablosu
ALTER TABLE hayvan ALTER COLUMN tur NVARCHAR(50) NOT NULL;
ALTER TABLE hayvan ALTER COLUMN kupe_no NVARCHAR(50) NULL;

-- 4. İlaç Tablosu (Barkod hariç diğerleri)
ALTER TABLE ilac ALTER COLUMN ad NVARCHAR(100) NOT NULL;
ALTER TABLE ilac ALTER COLUMN kategori NVARCHAR(50) NULL;

-- 7. Muayene Tablosu
ALTER TABLE muayene ALTER COLUMN teshis NVARCHAR(200) NULL;


DECLARE @sql NVARCHAR(MAX) = '';

SELECT @sql += 'ALTER TABLE koy DROP CONSTRAINT ' + QUOTENAME(name) + ';'
FROM sys.default_constraints
WHERE parent_object_id = OBJECT_ID('koy') 
  AND parent_column_id = COLUMNPROPERTY(OBJECT_ID('koy'), 'ilce', 'ColumnId');

EXEC sp_executesql @sql;

ALTER TABLE koy ALTER COLUMN ilce NVARCHAR(50) NULL;

-- 1. Arama ve filtreleme performansı için indeksler
CREATE INDEX IX_hayvan_kupe_no ON hayvan(kupe_no);
CREATE INDEX IX_hayvan_sahibi_ad_soyad ON hayvan_sahibi(ad_soyad);
CREATE INDEX IX_ilac_ad ON ilac(ad);
CREATE INDEX IX_muayene_tarih ON muayene(tarih);

-- 2. JOIN işlemlerini hızlandırmak için Foreign Key indeksleri
CREATE INDEX IX_hayvan_sahib_id ON hayvan(sahib_id);
CREATE INDEX IX_hayvan_sahibi_koy_id ON hayvan_sahibi(koy_id);
CREATE INDEX IX_muayene_hayvan_id ON muayene(hayvan_id);
CREATE INDEX IX_muayene_koy_id ON muayene(koy_id);
CREATE INDEX IX_satis_detay_satis_id ON satis_detay(satis_id);
CREATE INDEX IX_muayene_ilac_muayene_id ON muayene_ilac(muayene_id);

-- Örnek CHECK Constraint eklemeleri
ALTER TABLE ilac ADD CONSTRAINT CHK_ilac_stok CHECK (stok_miktari >= 0 AND kritik_stok >= 0);
ALTER TABLE ilac ADD CONSTRAINT CHK_ilac_fiyat CHECK (alis_fiyati >= 0 AND satis_fiyati >= 0);
ALTER TABLE satis_detay ADD CONSTRAINT CHK_satis_detay_adet CHECK (adet > 0);
ALTER TABLE muayene_ilac ADD CONSTRAINT CHK_muayene_ilac_adet CHECK (adet > 0);

ALTER TABLE koy
ADD il NVARCHAR(50),
	kapino NVARCHAR(6);
EXEC sp_rename 'koy.koy_adi', 'köy', 'COLUMN';

UPDATE koy
SET il = 'Muş',
    kapino = '01'
WHERE koy_id = 1;

UPDATE koy
SET il = 'Muş',
    kapino = '02'
WHERE koy_id = 2;

UPDATE koy
SET il = 'Muş',
    kapino = '03'
WHERE koy_id = 3;

UPDATE koy
SET il = 'Muş',
    kapino = '04'
WHERE koy_id = 4;

GO

GO
