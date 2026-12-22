namespace AkilliOgrenciYonetimSistemi.Entities
{
    public class OgrenciDers
    {
        public int Id { get; set; }
        public int OgrenciId { get; set; }
        public int DersId { get; set; }
        public double? Vize { get; set; }
        public double? Final { get; set; }
        public double? Ortalama => (Vize.HasValue && Final.HasValue) ? (Vize.Value * 0.4 + Final.Value * 0.6) : null;

        public Ogrenci Ogrenci { get; set; } = null!;
        public Ders Ders { get; set; } = null!;
    }
}
