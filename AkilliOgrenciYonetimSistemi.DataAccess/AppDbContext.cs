using AkilliOgrenciYonetimSistemi.Entities;
using Microsoft.EntityFrameworkCore;

namespace AkilliOgrenciYonetimSistemi.DataAccess
{
    public class AppDbContext : DbContext
    {
        public DbSet<Ogrenci> Ogrenciler { get; set; }
        public DbSet<Ders> Dersler { get; set; }
        public DbSet<OgrenciDers> OgrenciDersleri { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // SQLite veritabanı dosyasını uygulamanın çalıştığı klasörde oluşturur
            optionsBuilder.UseSqlite("Data Source=akilli_ogrenci.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Ortalama hesaplanan bir özellik (property) olduğu için veritabanı sütunu olmasın
            modelBuilder.Entity<OgrenciDers>().Ignore(od => od.Ortalama);

            // Örnek (Seed) Veriler
            modelBuilder.Entity<Ogrenci>().HasData(
                new Ogrenci { Id = 1, OgrenciNo = "2026001", Ad = "Ahmet", Soyad = "Yılmaz", Bolum = "Bilgisayar Mühendisliği", Email = "ahmet@ornek.com" },
                new Ogrenci { Id = 2, OgrenciNo = "2026002", Ad = "Ayşe", Soyad = "Demir", Bolum = "Yazılım Mühendisliği", Email = "ayse@ornek.com" }
            );

            modelBuilder.Entity<Ders>().HasData(
                new Ders { Id = 1, DersKodu = "BLM101", DersAdi = "Algoritma ve Programlama", Kredi = 4, OgretimGorevlisi = "Dr. Mehmet Kaya" },
                new Ders { Id = 2, DersKodu = "BLM202", DersAdi = "Veri Tabanı Yönetim Sistemleri", Kredi = 3, OgretimGorevlisi = "Prof. Dr. Zeynep Çelik" }
            );

            modelBuilder.Entity<OgrenciDers>().HasData(
                new OgrenciDers { Id = 1, OgrenciId = 1, DersId = 1, Vize = 80, Final = 90 },
                new OgrenciDers { Id = 2, OgrenciId = 2, DersId = 2, Vize = 70, Final = 85 }
            );
        }
    }
}