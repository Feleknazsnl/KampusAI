namespace AkilliOgrenciYonetimSistemi.Entities
{
    public class Ogrenci
    {
        public int Id { get; set; }
        public string OgrenciNo { get; set; } = string.Empty;
        public string Ad { get; set; } = string.Empty;
        public string Soyad { get; set; } = string.Empty;
        public string Bolum { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public ICollection<OgrenciDers> OgrenciDersleri { get; set; } = new List<OgrenciDers>();
    }
}
