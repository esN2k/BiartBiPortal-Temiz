using System.ComponentModel.DataAnnotations;

namespace BiartBiPortal.Models
{
    // BI raporlarını gruplamak için kategori tanımı
    public class Kategori
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Kategori adı gereklidir.")]
        [StringLength(100, ErrorMessage = "Kategori adı en fazla 100 karakter olabilir.")]
        [Display(Name = "Kategori Adı")]
        public string Ad { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
        [Display(Name = "Açıklama")]
        public string? Aciklama { get; set; }

        [Display(Name = "Oluşturma Tarihi")]
        public DateTime OlusturmaTarihi { get; set; } = DateTime.UtcNow;

        // kategori rapor iliski
        public List<RaporKategori> RaporKategorileri { get; set; } = new();
    }
}
