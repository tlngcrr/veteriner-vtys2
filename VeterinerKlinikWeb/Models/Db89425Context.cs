using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace VeterinerKlinikWeb.Models;

public partial class Db89425Context : DbContext
{
    public Db89425Context()
    {
    }

    public Db89425Context(DbContextOptions<Db89425Context> options)
        : base(options)
    {
    }

    public virtual DbSet<Admin> Admins { get; set; }

    public virtual DbSet<Hayvan> Hayvans { get; set; }

    public virtual DbSet<HayvanSahibi> HayvanSahibis { get; set; }

    public virtual DbSet<Ilac> Ilacs { get; set; }

    public virtual DbSet<Koy> Koys { get; set; }

    public virtual DbSet<Muayene> Muayenes { get; set; }

    public virtual DbSet<MuayeneIlac> MuayeneIlacs { get; set; }

    public virtual DbSet<Sati> Satis { get; set; }

    public virtual DbSet<SatisDetay> SatisDetays { get; set; }

    // Bağlantı dizesi Program.cs üzerinden appsettings.json (DefaultConnection) dosyasından okunur.

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Admin>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Admin__3214EC07EE43D28E");

            entity.ToTable("Admin");

            entity.HasIndex(e => e.KullaniciAdi, "UQ__Admin__E1FCC6565427C675").IsUnique();

            entity.Property(e => e.KullaniciAdi)
                .HasMaxLength(50)
                .HasColumnName("Kullanici_Adi");
            entity.Property(e => e.SifreHash)
                .HasMaxLength(64)
                .HasColumnName("Sifre_Hash");
        });

        modelBuilder.Entity<Hayvan>(entity =>
        {
            entity.HasKey(e => e.HayvanId).HasName("PK__hayvan__1FE4DB8D323E5A56");

            entity.ToTable("hayvan");

            entity.HasIndex(e => e.KupeNo, "IX_hayvan_kupe_no");

            entity.HasIndex(e => e.SahibId, "IX_hayvan_sahib_id");

            entity.Property(e => e.HayvanId).HasColumnName("hayvan_id");
            entity.Property(e => e.KupeNo)
                .HasMaxLength(50)
                .HasColumnName("kupe_no");
            entity.Property(e => e.SahibId).HasColumnName("sahib_id");
            entity.Property(e => e.Tur)
                .HasMaxLength(50)
                .HasColumnName("tur");

            entity.HasOne(d => d.Sahib).WithMany(p => p.Hayvans)
                .HasForeignKey(d => d.SahibId)
                .HasConstraintName("FK__hayvan__sahib_id__5070F446");
        });

        modelBuilder.Entity<HayvanSahibi>(entity =>
        {
            entity.HasKey(e => e.SahibId).HasName("PK__hayvan_s__BB124621546C3BC2");

            entity.ToTable("hayvan_sahibi");

            entity.HasIndex(e => e.AdSoyad, "IX_hayvan_sahibi_ad_soyad");

            entity.HasIndex(e => e.KoyId, "IX_hayvan_sahibi_koy_id");

            entity.Property(e => e.SahibId).HasColumnName("sahib_id");
            entity.Property(e => e.AdSoyad)
                .HasMaxLength(100)
                .HasColumnName("ad_soyad");
            entity.Property(e => e.KoyId).HasColumnName("koy_id");
            entity.Property(e => e.Telefon)
                .HasMaxLength(15)
                .HasColumnName("telefon");

            entity.HasOne(d => d.Koy).WithMany(p => p.HayvanSahibis)
                .HasForeignKey(d => d.KoyId)
                .HasConstraintName("FK__hayvan_sa__koy_i__4D94879B");
        });

        modelBuilder.Entity<Ilac>(entity =>
        {
            entity.HasKey(e => e.IlacId).HasName("PK__ilac__5739F6A708567499");

            entity.ToTable("ilac");

            entity.HasIndex(e => e.Ad, "IX_ilac_ad");

            entity.HasIndex(e => e.Barkod, "UQ__ilac__C641DC74BE3DDD55").IsUnique();

            entity.Property(e => e.IlacId).HasColumnName("ilac_id");
            entity.Property(e => e.Ad)
                .HasMaxLength(100)
                .HasColumnName("ad");
            entity.Property(e => e.AlisFiyati)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("alis_fiyati");
            entity.Property(e => e.Barkod)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("barkod");
            entity.Property(e => e.Kategori)
                .HasMaxLength(50)
                .HasColumnName("kategori");
            entity.Property(e => e.KritikStok)
                .HasDefaultValue(5)
                .HasColumnName("kritik_stok");
            entity.Property(e => e.SatisFiyati)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("satis_fiyati");
            entity.Property(e => e.SonKullanmaTarihi).HasColumnName("son_kullanma_tarihi");
            entity.Property(e => e.StokMiktari).HasColumnName("stok_miktari");
        });

        modelBuilder.Entity<Koy>(entity =>
        {
            entity.HasKey(e => e.KoyId).HasName("PK__koy__FA9FC3906B6CB087");

            entity.ToTable("koy");

            entity.Property(e => e.KoyId).HasColumnName("koy_id");
            entity.Property(e => e.Il)
                .HasMaxLength(50)
                .HasColumnName("il");
            entity.Property(e => e.Ilce)
                .HasMaxLength(50)
                .HasColumnName("ilce");
            entity.Property(e => e.Kapino)
                .HasMaxLength(6)
                .HasColumnName("kapino");
            entity.Property(e => e.KoyAdi)
                .HasMaxLength(100)
                .HasColumnName("koy_adi");
        });

        modelBuilder.Entity<Muayene>(entity =>
        {
            entity.HasKey(e => e.MuayeneId).HasName("PK__muayene__8ED7061108FC985F");

            entity.ToTable("muayene");

            entity.HasIndex(e => e.HayvanId, "IX_muayene_hayvan_id");

            entity.HasIndex(e => e.KoyId, "IX_muayene_koy_id");

            entity.HasIndex(e => e.Tarih, "IX_muayene_tarih");

            entity.Property(e => e.MuayeneId).HasColumnName("muayene_id");
            entity.Property(e => e.HayvanId).HasColumnName("hayvan_id");
            entity.Property(e => e.KoyId).HasColumnName("koy_id");
            entity.Property(e => e.MuayeneUcreti)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("muayene_ucreti");
            entity.Property(e => e.Tarih)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("tarih");
            entity.Property(e => e.Teshis)
                .HasMaxLength(200)
                .HasColumnName("teshis");

            entity.HasOne(d => d.Hayvan).WithMany(p => p.Muayenes)
                .HasForeignKey(d => d.HayvanId)
                .HasConstraintName("FK__muayene__hayvan___5FB337D6");

            entity.HasOne(d => d.Koy).WithMany(p => p.Muayenes)
                .HasForeignKey(d => d.KoyId)
                .HasConstraintName("FK__muayene__koy_id__5EBF139D");
        });

        modelBuilder.Entity<MuayeneIlac>(entity =>
        {
            entity.HasKey(e => e.MuayeneIlacId).HasName("PK__muayene___5499212DCA7219AA");

            entity.ToTable("muayene_ilac");

            entity.HasIndex(e => e.MuayeneId, "IX_muayene_ilac_muayene_id");

            entity.Property(e => e.MuayeneIlacId).HasColumnName("muayene_ilac_id");
            entity.Property(e => e.Adet).HasColumnName("adet");
            entity.Property(e => e.IlacId).HasColumnName("ilac_id");
            entity.Property(e => e.MuayeneId).HasColumnName("muayene_id");
            entity.Property(e => e.Ucret)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("ucret");

            entity.HasOne(d => d.Ilac).WithMany(p => p.MuayeneIlacs)
                .HasForeignKey(d => d.IlacId)
                .HasConstraintName("FK__muayene_i__ilac___6477ECF3");

            entity.HasOne(d => d.Muayene).WithMany(p => p.MuayeneIlacs)
                .HasForeignKey(d => d.MuayeneId)
                .HasConstraintName("FK__muayene_i__muaye__6383C8BA");
        });

        modelBuilder.Entity<Sati>(entity =>
        {
            entity.HasKey(e => e.SatisId).HasName("PK__satis__BD37A3E8D50BB0EF");

            entity.ToTable("satis");

            entity.Property(e => e.SatisId).HasColumnName("satis_id");
            entity.Property(e => e.Tarih)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("tarih");
            entity.Property(e => e.ToplamTutar)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("toplam_tutar");
        });

        modelBuilder.Entity<SatisDetay>(entity =>
        {
            entity.HasKey(e => e.SatisDetayId).HasName("PK__satis_de__FB638BF270E834C2");

            entity.ToTable("satis_detay");

            entity.HasIndex(e => e.SatisId, "IX_satis_detay_satis_id");

            entity.Property(e => e.SatisDetayId).HasColumnName("satis_detay_id");
            entity.Property(e => e.Adet).HasColumnName("adet");
            entity.Property(e => e.BirimFiyat)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("birim_fiyat");
            entity.Property(e => e.IlacId).HasColumnName("ilac_id");
            entity.Property(e => e.SatisId).HasColumnName("satis_id");

            entity.HasOne(d => d.Ilac).WithMany(p => p.SatisDetays)
                .HasForeignKey(d => d.IlacId)
                .HasConstraintName("FK__satis_det__ilac___5AEE82B9");

            entity.HasOne(d => d.Satis).WithMany(p => p.SatisDetays)
                .HasForeignKey(d => d.SatisId)
                .HasConstraintName("FK__satis_det__satis__59FA5E80");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
