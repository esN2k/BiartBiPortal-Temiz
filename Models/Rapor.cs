using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace BiartBiPortal.Models
{
    // BIART'ta raporların tutulduğu ana varlık
    public class Rapor
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Rapor başlığı gereklidir.")]
        [StringLength(200, ErrorMessage = "Başlık en fazla 200 karakter olabilir.")]
        [Display(Name = "Başlık")]
        public string Baslik { get; set; } = string.Empty;

        [Required(ErrorMessage = "Rapor içeriği gereklidir.")]
        [Display(Name = "İçerik")]
        public string Icerik { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Özet en fazla 1000 karakter olabilir.")]
        [Display(Name = "Özet")]
        public string? Ozet { get; set; }

        [Display(Name = "Oluşturma Tarihi")]
        public DateTime OlusturmaTarihi { get; set; } = DateTime.UtcNow;

        [Display(Name = "Güncelleme Tarihi")]
        public DateTime? GuncellemeTarihi { get; set; }

        [Display(Name = "Yayın Tarihi")]
        public DateTime? YayinTarihi { get; set; }

        [Display(Name = "Yayınlandı")]
        public bool Yayinlandi { get; set; } = false;

        [Display(Name = "Oluşturan Kullanıcı")]
        public string? OlusturanKullaniciId { get; set; }

        // rapor olusturan kullanici
        public IdentityUser? OlusturanKullanici { get; set; }
        // rapor kategori baglanti
        public List<RaporKategori> RaporKategorileri { get; set; } = new();
    }
}
