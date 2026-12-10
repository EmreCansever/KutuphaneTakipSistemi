using KutuphaneTakip.Entities.Ortak;
using KutuphaneTakip.Entities.Varliklar;
using Microsoft.EntityFrameworkCore;

namespace KutuphaneTakip.DataAccess.Baglam
{
    /// <summary>EF Core veritabanı bağlamı (SQLite). Tablolar, ilişkiler ve kısıtlar burada tanımlanır.</summary>
    public class KutuphaneDbContext : DbContext
    {
        private readonly string? baglantiDizesi;

        public KutuphaneDbContext() { }

        public KutuphaneDbContext(string baglantiDizesi)
        {
            this.baglantiDizesi = baglantiDizesi;
        }

        public DbSet<Kitap> Kitaplar => Set<Kitap>();
        public DbSet<Yazar> Yazarlar => Set<Yazar>();
        public DbSet<Kategori> Kategoriler => Set<Kategori>();
        public DbSet<Yayinevi> Yayinevleri => Set<Yayinevi>();
        public DbSet<Uye> Uyeler => Set<Uye>();
        public DbSet<Personel> Personeller => Set<Personel>();
        public DbSet<Odunc> Oduncler => Set<Odunc>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
                optionsBuilder.UseSqlite(baglantiDizesi ?? VeritabaniAyarlari.BaglantiDizesi());
        }

        protected override void OnModelCreating(ModelBuilder model)
        {
            model.Entity<Kategori>(e =>
            {
                e.ToTable("Kategoriler");
                e.Property(k => k.Ad).IsRequired().HasMaxLength(60);
                e.HasIndex(k => k.Ad).IsUnique();
            });

            model.Entity<Yazar>(e =>
            {
                e.ToTable("Yazarlar");
                e.Property(y => y.Ad).IsRequired().HasMaxLength(60);
                e.Property(y => y.Soyad).HasMaxLength(60);
                e.Property(y => y.Ulke).HasMaxLength(60);
            });

            model.Entity<Yayinevi>(e =>
            {
                e.ToTable("Yayinevleri");
                e.Property(y => y.Ad).IsRequired().HasMaxLength(80);
                e.HasIndex(y => y.Ad).IsUnique();
            });

            model.Entity<Kitap>(e =>
            {
                e.ToTable("Kitaplar");
                e.Property(k => k.Isbn).IsRequired().HasMaxLength(17);
                e.HasIndex(k => k.Isbn).IsUnique();
                e.Property(k => k.Ad).IsRequired().HasMaxLength(150);
                e.Property(k => k.RafNo).HasMaxLength(20);
                e.Property(k => k.Ozet).HasMaxLength(1000);

                e.HasOne(k => k.Kategori).WithMany(c => c.Kitaplar).HasForeignKey(k => k.KategoriId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(k => k.Yazar).WithMany(y => y.Kitaplar).HasForeignKey(k => k.YazarId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(k => k.Yayinevi).WithMany(y => y.Kitaplar).HasForeignKey(k => k.YayineviId).OnDelete(DeleteBehavior.SetNull);
            });

            model.Entity<Uye>(e =>
            {
                e.ToTable("Uyeler");
                e.Property(u => u.UyeNo).IsRequired().HasMaxLength(10);
                e.HasIndex(u => u.UyeNo).IsUnique();
                e.Property(u => u.Ad).IsRequired().HasMaxLength(50);
                e.Property(u => u.Soyad).IsRequired().HasMaxLength(50);
                e.Property(u => u.Telefon).HasMaxLength(20);
                e.Property(u => u.Eposta).HasMaxLength(100);
                e.Property(u => u.UyelikTuru).HasConversion<int>();
            });

            model.Entity<Personel>(e =>
            {
                e.ToTable("Personeller");
                e.Property(p => p.KullaniciAdi).IsRequired().HasMaxLength(30);
                e.HasIndex(p => p.KullaniciAdi).IsUnique();
                e.Property(p => p.Ad).IsRequired().HasMaxLength(50);
                e.Property(p => p.Soyad).IsRequired().HasMaxLength(50);
                e.Property(p => p.ParolaOzeti).IsRequired();
                e.Property(p => p.ParolaTuzu).IsRequired();
                e.Property(p => p.Rol).HasConversion<int>();
            });

            model.Entity<Odunc>(e =>
            {
                e.ToTable("Oduncler");
                // SQLite decimal türünü doğrudan desteklemez; sıralama/toplama için double olarak saklanır
                e.Property(o => o.Ceza).HasConversion<double>();
                e.Property(o => o.Not).HasMaxLength(250);
                e.HasIndex(o => new { o.UyeId, o.IadeTarihi });

                e.HasOne(o => o.Kitap).WithMany(k => k.Oduncler).HasForeignKey(o => o.KitapId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(o => o.Uye).WithMany(u => u.Oduncler).HasForeignKey(o => o.UyeId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(o => o.Personel).WithMany(p => p.VerdigiOduncler).HasForeignKey(o => o.PersonelId).OnDelete(DeleteBehavior.SetNull);
            });
        }

        /// <summary>Güncellenen kayıtların GuncellemeTarihi alanını otomatik doldurur.</summary>
        public override int SaveChanges()
        {
            foreach (var giris in ChangeTracker.Entries<BaseEntity>())
            {
                if (giris.State == EntityState.Modified)
                    giris.Entity.GuncellemeTarihi = DateTime.Now;
            }
            return base.SaveChanges();
        }
    }
}
