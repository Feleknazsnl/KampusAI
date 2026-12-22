using AkilliOgrenciYonetimSistemi.DataAccess;
using AkilliOgrenciYonetimSistemi.Entities;

namespace AkilliOgrenciYonetimSistemi.Business
{
    public class DersManager
    {
        public List<Ders> TumDersleriGetir()
        {
            using var context = new AppDbContext();
            return context.Dersler.OrderBy(d => d.DersAdi).ToList();
        }

        public void DersEkle(Ders ders)
        {
            using var context = new AppDbContext();
            context.Dersler.Add(ders);
            context.SaveChanges();
        }

        public void DersGuncelle(Ders ders)
        {
            using var context = new AppDbContext();
            context.Dersler.Update(ders);
            context.SaveChanges();
        }

        public void DersSil(int id)
        {
            using var context = new AppDbContext();
            var silinecek = context.Dersler.Find(id);
            if (silinecek != null)
            {
                context.Dersler.Remove(silinecek);
                context.SaveChanges();
            }
        }
    }
}
