using AkilliOgrenciYonetimSistemi.DataAccess;
using AkilliOgrenciYonetimSistemi.Entities;
using Microsoft.EntityFrameworkCore;

namespace AkilliOgrenciYonetimSistemi.Business
{
    public class OgrenciDersManager
    {
        public List<OgrenciDers> TumKayitlariGetir()
        {
            using var context = new AppDbContext();
            return context.OgrenciDersleri
                .Include(od => od.Ogrenci)
                .Include(od => od.Ders)
                .ToList();
        }

        public void NotKaydet(OgrenciDers kayit)
        {
            using var context = new AppDbContext();
            if (kayit.Id == 0)
                context.OgrenciDersleri.Add(kayit);
            else
                context.OgrenciDersleri.Update(kayit);
            context.SaveChanges();
        }

        public void KayitSil(int id)
        {
            using var context = new AppDbContext();
            var silinecek = context.OgrenciDersleri.Find(id);
            if (silinecek != null)
            {
                context.OgrenciDersleri.Remove(silinecek);
                context.SaveChanges();
            }
        }
        public void KayitEkle(OgrenciDers kayit)
        {
            using var context = new AppDbContext();
            context.OgrenciDersleri.Add(kayit);
            context.SaveChanges();
        }
        public void KayitGuncelle(OgrenciDers kayit)
        {
            using var context = new AppDbContext();
            context.OgrenciDersleri.Update(kayit);
            context.SaveChanges();
        }


    }
}


