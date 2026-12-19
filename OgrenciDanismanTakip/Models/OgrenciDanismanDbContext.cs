using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace OgrenciDanismanTakip.Models;

public partial class OgrenciDanismanDbContext : DbContext
{
    public OgrenciDanismanDbContext()
    {
    }

    public OgrenciDanismanDbContext(DbContextOptions<OgrenciDanismanDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Danisman> Danismen { get; set; }

    public virtual DbSet<DanismanSlot> DanismanSlots { get; set; }

    public virtual DbSet<GeriBildirim> GeriBildirims { get; set; }

    public virtual DbSet<GrupUyesi> GrupUyesis { get; set; }

    public virtual DbSet<Kullanici> Kullanicis { get; set; }

    public virtual DbSet<Ogrenci> Ogrencis { get; set; }

    public virtual DbSet<ProjeGorevi> ProjeGorevis { get; set; }

    public virtual DbSet<ProjeGrubu> ProjeGrubus { get; set; }

    public virtual DbSet<Randevu> Randevus { get; set; }

    public virtual DbSet<Teslim> Teslims { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost;Database=OgrenciDanismanDB;Trusted_Connection=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Danisman>(entity =>
        {
            entity.HasKey(e => e.DanismanId).HasName("PK__Danisman__C394F02CD7881AB9");

            entity.ToTable("Danisman");

            entity.HasIndex(e => e.KullaniciId, "UQ__Danisman__E011F09A628DA705").IsUnique();

            entity.Property(e => e.DanismanId).HasColumnName("DanismanID");
            entity.Property(e => e.AdSoyad).HasMaxLength(100);
            entity.Property(e => e.KullaniciId).HasColumnName("KullaniciID");
            entity.Property(e => e.OfisNo).HasMaxLength(30);
            entity.Property(e => e.Unvan).HasMaxLength(50);

            entity.HasOne(d => d.Kullanici).WithOne(p => p.Danisman)
                .HasForeignKey<Danisman>(d => d.KullaniciId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Danisman__Kullan__68487DD7");
        });

        modelBuilder.Entity<DanismanSlot>(entity =>
        {
            entity.HasKey(e => e.SlotId).HasName("PK__Danisman__0A124A4F4BE2791B");

            entity.ToTable("DanismanSlot");

            entity.Property(e => e.SlotId).HasColumnName("SlotID");
            entity.Property(e => e.DanismanId).HasColumnName("DanismanID");

            entity.HasOne(d => d.Danisman).WithMany(p => p.DanismanSlots)
                .HasForeignKey(d => d.DanismanId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__DanismanS__Danis__76969D2E");
        });

        modelBuilder.Entity<GeriBildirim>(entity =>
        {
            entity.HasKey(e => e.GeriBildirimId).HasName("PK__GeriBild__F726764F6195B921");

            entity.ToTable("GeriBildirim");

            entity.Property(e => e.GeriBildirimId).HasColumnName("GeriBildirimID");
            entity.Property(e => e.DanismanId).HasColumnName("DanismanID");
            entity.Property(e => e.Karar).HasMaxLength(30);
            entity.Property(e => e.Tarih).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.TeslimId).HasColumnName("TeslimID");

            entity.HasOne(d => d.Danisman).WithMany(p => p.GeriBildirims)
                .HasForeignKey(d => d.DanismanId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__GeriBildi__Danis__114A936A");

            entity.HasOne(d => d.Teslim).WithMany(p => p.GeriBildirims)
                .HasForeignKey(d => d.TeslimId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__GeriBildi__Tesli__10566F31");
        });

        modelBuilder.Entity<GrupUyesi>(entity =>
        {
            entity.HasKey(e => e.UyeId).HasName("PK__GrupUyes__76F7D9EFEA0FCE21");

            entity.ToTable("GrupUyesi", tb => tb.HasTrigger("trg_MaxIkiGrupUyesi"));

            entity.HasIndex(e => e.OgrenciId, "UQ__GrupUyes__E497E6D53C1EFCE2").IsUnique();

            entity.Property(e => e.UyeId).HasColumnName("UyeID");
            entity.Property(e => e.GrupId).HasColumnName("GrupID");
            entity.Property(e => e.GrupRol)
                .HasMaxLength(30)
                .HasDefaultValue("Uye");
            entity.Property(e => e.OgrenciId).HasColumnName("OgrenciID");

            entity.HasOne(d => d.Grup).WithMany(p => p.GrupUyesis)
                .HasForeignKey(d => d.GrupId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__GrupUyesi__GrupI__71D1E811");

            entity.HasOne(d => d.Ogrenci).WithOne(p => p.GrupUyesi)
                .HasForeignKey<GrupUyesi>(d => d.OgrenciId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__GrupUyesi__Ogren__72C60C4A");
        });

        modelBuilder.Entity<Kullanici>(entity =>
        {
            entity.HasKey(e => e.KullaniciId).HasName("PK__Kullanic__E011F09BEBA06C83");

            entity.ToTable("Kullanici");

            entity.HasIndex(e => e.Eposta, "UQ__Kullanic__03ABA3913BDEBC5B").IsUnique();

            entity.Property(e => e.KullaniciId).HasColumnName("KullaniciID");
            entity.Property(e => e.Eposta).HasMaxLength(100);
            entity.Property(e => e.OlusturmaTarihi).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Rol).HasMaxLength(20);
            entity.Property(e => e.SifreHash).HasMaxLength(255);
        });

        modelBuilder.Entity<Ogrenci>(entity =>
        {
            entity.HasKey(e => e.OgrenciId).HasName("PK__Ogrenci__E497E6D4500320AD");

            entity.ToTable("Ogrenci");

            entity.HasIndex(e => e.KullaniciId, "UQ__Ogrenci__E011F09A736C6F24").IsUnique();

            entity.HasIndex(e => e.OgrenciNo, "UQ__Ogrenci__E497FE1AFF0A82F9").IsUnique();

            entity.Property(e => e.OgrenciId).HasColumnName("OgrenciID");
            entity.Property(e => e.AdSoyad).HasMaxLength(100);
            entity.Property(e => e.Bolum)
                .HasMaxLength(100)
                .HasDefaultValue("Yazılım Mühendisliği");
            entity.Property(e => e.KullaniciId).HasColumnName("KullaniciID");
            entity.Property(e => e.OgrenciNo).HasMaxLength(20);

            entity.HasOne(d => d.Kullanici).WithOne(p => p.Ogrenci)
                .HasForeignKey<Ogrenci>(d => d.KullaniciId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Ogrenci__Kullani__6477ECF3");
        });

        modelBuilder.Entity<ProjeGorevi>(entity =>
        {
            entity.HasKey(e => e.GorevId).HasName("PK__ProjeGor__2BC59949FBD1D166");

            entity.ToTable("ProjeGorevi");

            entity.Property(e => e.GorevId).HasColumnName("GorevID");
            entity.Property(e => e.Baslik).HasMaxLength(150);
            entity.Property(e => e.DanismanId).HasColumnName("DanismanID");
            entity.Property(e => e.Durum)
                .HasMaxLength(30)
                .HasDefaultValue("Atandi");
            entity.Property(e => e.GrupId).HasColumnName("GrupID");

            entity.HasOne(d => d.Danisman).WithMany(p => p.ProjeGorevis)
                .HasForeignKey(d => d.DanismanId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ProjeGore__Danis__02FC7413");

            entity.HasOne(d => d.Grup).WithMany(p => p.ProjeGorevis)
                .HasForeignKey(d => d.GrupId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ProjeGore__GrupI__02084FDA");
        });

        modelBuilder.Entity<ProjeGrubu>(entity =>
        {
            entity.HasKey(e => e.GrupId).HasName("PK__ProjeGru__8111F2DD7BFCE36A");

            entity.ToTable("ProjeGrubu");

            entity.Property(e => e.GrupId).HasColumnName("GrupID");
            entity.Property(e => e.DanismanId).HasColumnName("DanismanID");
            entity.Property(e => e.GrupAdi).HasMaxLength(100);
            entity.Property(e => e.OlusturmaTarihi).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.ProjeBasligi).HasMaxLength(200);

            entity.HasOne(d => d.Danisman).WithMany(p => p.ProjeGrubus)
                .HasForeignKey(d => d.DanismanId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ProjeGrub__Danis__6C190EBB");
        });

        modelBuilder.Entity<Randevu>(entity =>
        {
            entity.HasKey(e => e.RandevuId).HasName("PK__Randevu__B795F36B05105CDB");

            entity.ToTable("Randevu");

            entity.Property(e => e.RandevuId).HasColumnName("RandevuID");
            entity.Property(e => e.Durum)
                .HasMaxLength(20)
                .HasDefaultValue("Bekliyor");
            entity.Property(e => e.GrupId).HasColumnName("GrupID");
            entity.Property(e => e.Konu).HasMaxLength(250);
            entity.Property(e => e.SlotId).HasColumnName("SlotID");
            entity.Property(e => e.TalepTarihi).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Grup).WithMany(p => p.Randevus)
                .HasForeignKey(d => d.GrupId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Randevu__GrupID__7C4F7684");

            entity.HasOne(d => d.Slot).WithMany(p => p.Randevus)
                .HasForeignKey(d => d.SlotId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Randevu__SlotID__7D439ABD");
        });

        modelBuilder.Entity<Teslim>(entity =>
        {
            entity.HasKey(e => e.TeslimId).HasName("PK__Teslim__698351C23F3971DC");

            entity.ToTable("Teslim");

            entity.Property(e => e.TeslimId).HasColumnName("TeslimID");
            entity.Property(e => e.DosyaYolu).HasMaxLength(300);
            entity.Property(e => e.Durum)
                .HasMaxLength(30)
                .HasDefaultValue("Incelemede");
            entity.Property(e => e.GorevId).HasColumnName("GorevID");
            entity.Property(e => e.GrupId).HasColumnName("GrupID");
            entity.Property(e => e.TeslimTarihi).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.VersiyonNo).HasDefaultValue(1);

            entity.HasOne(d => d.Gorev).WithMany(p => p.Teslims)
                .HasForeignKey(d => d.GorevId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Teslim__GorevID__0A9D95DB");

            entity.HasOne(d => d.Grup).WithMany(p => p.Teslims)
                .HasForeignKey(d => d.GrupId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Teslim__GrupID__0B91BA14");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
