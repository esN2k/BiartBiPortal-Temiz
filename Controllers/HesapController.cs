using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BiartBiPortal.Controllers
{
    // Giris/Cikis islemleri
    public class HesapController : Controller
    {
        private readonly SignInManager<IdentityUser> _signInManager;

        public HesapController(SignInManager<IdentityUser> signInManager)
        {
            _signInManager = signInManager;
        }

        // Giris formu
        public IActionResult Giris()
        {
            // giris formu
            return View();
        }

        // Giris yap
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Giris(string email, string password)
        {
            // giris yap
            var sonuc = await _signInManager.PasswordSignInAsync(email, password, false, false);
            if (sonuc.Succeeded)
            {
                return RedirectToAction("Index", "Anasayfa");
            }
            ModelState.AddModelError("", "Giris basarisiz");
            return View();
        }

        // Cikis yap
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cikis()
        {
            // cikis yap
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Anasayfa");
        }
    }
}
