using System.Security.Claims;
using BiartBiPortal.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BiartBiPortal.Controllers
{
    // Rapor yonetimi (Admin)
    [Authorize(Roles = "Admin")]
    public class RaporController : Controller
    {
        private readonly VeritabaniContext _db;

        public RaporController(VeritabaniContext db)
        {
            _db = db;
        }

        // Tum raporlari listele
        public IActionResult Liste()
        {
            // rapor liste (admin)
            var raporlar = _db.Raporlar
                .Include(r => r.RaporKategorileri)
                .ThenInclude(rk => rk.Kategori)
                .ToList();

            return View(raporlar);
        }

        // Yeni rapor formu
        public IActionResult Ekle()
        {
            // rapor ekle form (admin)
            ViewBag.Kategoriler = _db.Kategoriler.ToList();
            return View();
        }

        // Yeni rapor kaydet
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Ekle(Rapor rapor, int[] KategoriIdler)
        {
            // rapor ekle kaydet (admin)
            if (ModelState.IsValid)
            {
                rapor.OlusturanKullaniciId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                rapor.OlusturmaTarihi = DateTime.Now;
                if (rapor.Yayinlandi)
                {
                    rapor.YayinTarihi = DateTime.Now;
                }

                _db.Raporlar.Add(rapor);
                _db.SaveChanges();

                if (KategoriIdler != null)
                {
                    foreach (var kategoriId in KategoriIdler)
                    {
                        _db.RaporKategorileri.Add(new RaporKategori
                        {
                            RaporId = rapor.Id,
                            KategoriId = kategoriId
                        });
                    }
                    _db.SaveChanges();
                }

                return RedirectToAction(nameof(Liste));
            }

            ViewBag.Kategoriler = _db.Kategoriler.ToList();
            return View(rapor);
        }

        // Rapor duzenle
        public IActionResult Duzenle(int id)
        {
            // rapor duzenle form (admin)
            var rapor = _db.Raporlar
                .Include(r => r.RaporKategorileri)
                .FirstOrDefault(r => r.Id == id);

            if (rapor == null)
            {
                return NotFound();
            }

            ViewBag.Kategoriler = _db.Kategoriler.ToList();
            ViewBag.SecilenKategoriler = rapor.RaporKategorileri.Select(rk => rk.KategoriId).ToList();
            return View(rapor);
        }

        // Rapor guncelle
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Duzenle(Rapor rapor, int[] KategoriIdler)
        {
            // rapor duzenle kaydet (admin)
            if (ModelState.IsValid)
            {
                var mevcutRapor = _db.Raporlar
                    .Include(r => r.RaporKategorileri)
                    .FirstOrDefault(r => r.Id == rapor.Id);

                if (mevcutRapor == null)
                {
                    return NotFound();
                }

                mevcutRapor.Baslik = rapor.Baslik;
                mevcutRapor.Ozet = rapor.Ozet;
                mevcutRapor.Icerik = rapor.Icerik;
                mevcutRapor.Yayinlandi = rapor.Yayinlandi;
                mevcutRapor.GuncellemeTarihi = DateTime.Now;

                if (mevcutRapor.Yayinlandi && mevcutRapor.YayinTarihi == null)
                {
                    mevcutRapor.YayinTarihi = DateTime.Now;
                }
                else if (!mevcutRapor.Yayinlandi)
                {
                    mevcutRapor.YayinTarihi = null;
                }

                var eskiIliskiler = _db.RaporKategorileri.Where(rk => rk.RaporId == mevcutRapor.Id);
                _db.RaporKategorileri.RemoveRange(eskiIliskiler);

                if (KategoriIdler != null)
                {
                    foreach (var kategoriId in KategoriIdler)
                    {
                        _db.RaporKategorileri.Add(new RaporKategori
                        {
                            RaporId = mevcutRapor.Id,
                            KategoriId = kategoriId
                        });
                    }
                }

                _db.SaveChanges();
                return RedirectToAction(nameof(Liste));
            }

            ViewBag.Kategoriler = _db.Kategoriler.ToList();
            ViewBag.SecilenKategoriler = KategoriIdler?.ToList() ?? new List<int>();
            return View(rapor);
        }

        // Rapor sil
        [HttpPost]
        public IActionResult Sil(int id)
        {
            // rapor sil (admin)
            var rapor = _db.Raporlar.Find(id);
            if (rapor != null)
            {
                var iliskiler = _db.RaporKategorileri.Where(rk => rk.RaporId == id);
                _db.RaporKategorileri.RemoveRange(iliskiler);

                _db.Raporlar.Remove(rapor);
                _db.SaveChanges();
            }
            return RedirectToAction(nameof(Liste));
        }
    }
}
