using AkilliOgrenciYonetimSistemi.DataAccess;
using AkilliOgrenciYonetimSistemi.Entities;
using Microsoft.EntityFrameworkCore;

namespace AkilliOgrenciYonetimSistemi.Business
{
    public class OgrenciManager
    {
        public List<Ogrenci> TumOgrencileriGetir()
        {
            using var context = new AppDbContext();
            return context.Ogrenciler.OrderBy(o => o.Ad).ToList();
        }

        public void OgrenciEkle(Ogrenci ogrenci)
        {
            using var context = new AppDbContext();
            context.Ogrenciler.Add(ogrenci);
            context.SaveChanges();
        }

        public void OgrenciGuncelle(Ogrenci ogrenci)
        {
            using var context = new AppDbContext();
            context.Ogrenciler.Update(ogrenci);
            context.SaveChanges();
        }

        public void OgrenciSil(int id)
        {
            using var context = new AppDbContext();
            var silinecek = context.Ogrenciler.Find(id);
            if (silinecek != null)
            {
                context.Ogrenciler.Remove(silinecek);
                context.SaveChanges();
            }
        }
    }
}

