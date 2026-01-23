using BiartBiPortal.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BiartBiPortal.Controllers
{
    // Kullanici rapor goruntuleme ekrani
    [Authorize]
    public class RaporlarController : Controller
    {
        private readonly VeritabaniContext _db;

        public RaporlarController(VeritabaniContext db)
        {
            _db = db;
        }

        // Yayinlanmis raporlari listele (basit foreach mantigi)
        public IActionResult Liste(int? kategoriId, string? arama)
        {
            // rapor liste (kullanici)
            var tumRaporlar = _db.Raporlar
                .Include(r => r.RaporKategorileri)
                .ThenInclude(rk => rk.Kategori)
                .ToList();

            var raporlar = new List<Rapor>();
            foreach (var rapor in tumRaporlar)
            {
                // yayinli rapor filtre
                if (rapor.Yayinlandi)
                {
                    raporlar.Add(rapor);
                }
            }

            if (kategoriId != null)
            {
                // kategori filtre
                var filtreliRaporlar = new List<Rapor>();
                foreach (var rapor in raporlar)
                {
                    foreach (var rk in rapor.RaporKategorileri)
                    {
                        if (rk.KategoriId == kategoriId)
                        {
                            filtreliRaporlar.Add(rapor);
                            break;
                        }
                    }
                }
                raporlar = filtreliRaporlar;
            }

            if (!string.IsNullOrEmpty(arama))
            {
                // arama filtre
                var aramaRaporlar = new List<Rapor>();
                foreach (var rapor in raporlar)
                {
                    var baslikVar = rapor.Baslik.Contains(arama, StringComparison.OrdinalIgnoreCase);
                    var ozetVar = rapor.Ozet != null && rapor.Ozet.Contains(arama, StringComparison.OrdinalIgnoreCase);
                    if (baslikVar || ozetVar)
                    {
                        aramaRaporlar.Add(rapor);
                    }
                }
                raporlar = aramaRaporlar;
            }

            ViewBag.Kategoriler = _db.Kategoriler.ToList();
            ViewBag.SecilenKategori = kategoriId;
            ViewBag.Arama = arama;

            return View(raporlar);
        }

        // Rapor detayi
        public IActionResult Detay(int id)
        {
            // rapor detay (kullanici)
            var rapor = _db.Raporlar
                .Include(r => r.RaporKategorileri)
                .ThenInclude(rk => rk.Kategori)
                .FirstOrDefault(r => r.Id == id);

            if (rapor == null || !rapor.Yayinlandi)
            {
                return NotFound();
            }

            return View(rapor);
        }
    }
}
