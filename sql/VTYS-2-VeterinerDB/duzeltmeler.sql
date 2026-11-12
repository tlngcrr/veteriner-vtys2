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

GO
