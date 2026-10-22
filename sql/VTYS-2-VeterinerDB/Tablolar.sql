USE VeterinerDB;
GO

-- 1. Koy Tablosu
CREATE TABLE koy (
    koy_id INT IDENTITY(1,1) PRIMARY KEY,
    koy_adi VARCHAR(100) NOT NULL,
    ilce VARCHAR(50) DEFAULT 'Varto'
);

-- 2. Hayvan Sahibi Tablosu
CREATE TABLE hayvan_sahibi (
    sahib_id INT IDENTITY(1,1) PRIMARY KEY,
    ad_soyad VARCHAR(100) NOT NULL,
    telefon VARCHAR(15),
    koy_id INT FOREIGN KEY REFERENCES koy(koy_id)
);

-- 3. Hayvan Tablosu
CREATE TABLE hayvan (
    hayvan_id INT IDENTITY(1,1) PRIMARY KEY,
    tur VARCHAR(50) NOT NULL, -- Sýðýr, Koyun, Keçi vb.
    kupe_no VARCHAR(50),
    sahib_id INT FOREIGN KEY REFERENCES hayvan_sahibi(sahib_id)
);

-- 4. Ýlaç Tablosu
CREATE TABLE ilac (
    ilac_id INT IDENTITY(1,1) PRIMARY KEY,
    ad VARCHAR(100) NOT NULL,
    barkod VARCHAR(50) UNIQUE,
    kategori VARCHAR(50),
    alis_fiyati DECIMAL(10,2),
    satis_fiyati DECIMAL(10,2),
    stok_miktari INT NOT NULL,
    kritik_stok INT DEFAULT 5,
    son_kullanma_tarihi DATE
);

-- 5. Satýþ Tablosu
CREATE TABLE satis (
    satis_id INT IDENTITY(1,1) PRIMARY KEY,
    tarih DATETIME DEFAULT GETDATE(),
    toplam_tutar DECIMAL(10,2)
);

-- 6. Satýþ Detay Tablosu
CREATE TABLE satis_detay (
    satis_detay_id INT IDENTITY(1,1) PRIMARY KEY,
    satis_id INT FOREIGN KEY REFERENCES satis(satis_id),
    ilac_id INT FOREIGN KEY REFERENCES ilac(ilac_id),
    adet INT NOT NULL,
    birim_fiyat DECIMAL(10,2) NOT NULL
);

-- 7. Muayene Tablosu
CREATE TABLE muayene (
    muayene_id INT IDENTITY(1,1) PRIMARY KEY,
    tarih DATETIME DEFAULT GETDATE(),
    koy_id INT FOREIGN KEY REFERENCES koy(koy_id),
    hayvan_id INT FOREIGN KEY REFERENCES hayvan(hayvan_id),
    teshis VARCHAR(200),
    muayene_ucreti DECIMAL(10,2) DEFAULT 0
);

-- 8. Muayene Ýlaç Tablosu
CREATE TABLE muayene_ilac (
    muayene_ilac_id INT IDENTITY(1,1) PRIMARY KEY,
    muayene_id INT FOREIGN KEY REFERENCES muayene(muayene_id),
    ilac_id INT FOREIGN KEY REFERENCES ilac(ilac_id),
    adet INT NOT NULL,
    ucret DECIMAL(10,2) NOT NULL
);
GO