using BiartBiPortal.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BiartBiPortal.Controllers
{
    // Kategori yonetimi (Admin)
    [Authorize(Roles = "Admin")]
    public class KategoriController : Controller
    {
        private readonly VeritabaniContext _db;

        public KategoriController(VeritabaniContext db)
        {
            _db = db;
        }

        // Tum kategorileri listele
        public IActionResult Liste()
        {
            // kategori liste
            var kategoriler = _db.Kategoriler.ToList();
            return View(kategoriler);
        }

        // Yeni kategori ekleme formu
        public IActionResult Ekle()
        {
            // kategori ekle form
            return View();
        }

        // Yeni kategori kaydet
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Ekle(Kategori kategori)
        {
            // kategori ekle kaydet
            if (ModelState.IsValid)
            {
                kategori.OlusturmaTarihi = DateTime.Now;
                _db.Kategoriler.Add(kategori);
                _db.SaveChanges();
                return RedirectToAction(nameof(Liste));
            }
            return View(kategori);
        }

        // Kategori duzenleme formu
        public IActionResult Duzenle(int id)
        {
            // kategori duzenle form
            var kategori = _db.Kategoriler.Find(id);
            if (kategori == null)
            {
                return NotFound();
            }
            return View(kategori);
        }

        // Kategori guncelle
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Duzenle(Kategori kategori)
        {
            // kategori duzenle kaydet
            if (ModelState.IsValid)
            {
                _db.Kategoriler.Update(kategori);
                _db.SaveChanges();
                return RedirectToAction(nameof(Liste));
            }
            return View(kategori);
        }

        // Kategori sil
        [HttpPost]
        public IActionResult Sil(int id)
        {
            // kategori sil
            var kategori = _db.Kategoriler.Find(id);
            if (kategori != null)
            {
                _db.Kategoriler.Remove(kategori);
                _db.SaveChanges();
            }
            return RedirectToAction(nameof(Liste));
        }
    }
}
