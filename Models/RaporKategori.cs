namespace BiartBiPortal.Models
{
    // Rapor ile kategori arasındaki N-N ilişki tablosu
    public class RaporKategori
    {
        // rapor kategori baglanti
        public int RaporId { get; set; }
        public Rapor Rapor { get; set; } = null!;

        public int KategoriId { get; set; }
        public Kategori Kategori { get; set; } = null!;
    }
}
