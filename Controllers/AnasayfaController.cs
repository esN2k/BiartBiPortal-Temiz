using System.Diagnostics;
using BiartBiPortal.Models;
using Microsoft.AspNetCore.Mvc;

namespace BiartBiPortal.Controllers
{
    // BIART stajyer portalinin ana ekrani
    public class AnasayfaController : Controller
    {
        public IActionResult Index()
        {
            // ana sayfa ekrani
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Hata()
        {
            // hata ekrani
            return View(new HataViewModel
            {
                IstekId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}
