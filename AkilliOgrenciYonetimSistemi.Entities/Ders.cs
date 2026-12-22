namespace AkilliOgrenciYonetimSistemi.Entities
{
    public class Ders
    {
        public int Id { get; set; }
        public string DersKodu { get; set; } = string.Empty;
        public string DersAdi { get; set; } = string.Empty;
        public int Kredi { get; set; }
        public string OgretimGorevlisi { get; set; } = string.Empty;

        public ICollection<OgrenciDers> OgrenciDersleri { get; set; } = new List<OgrenciDers>();
    }
}