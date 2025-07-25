using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using reservation.Models;
using System.Diagnostics;
using System.Linq;

namespace reservation.Controllers
{
    public class KategoriController : Controller
    {// Constructor: Veritabanı bağlamını denetleyiciye enjekte eder.
        private readonly AppDbContext _context;

        public KategoriController(AppDbContext context)
        {
            _context = context;
        }
        // Ürünlerin listelendiği ana sayfa. Ürünleri Kategori bilgileriyle birlikte veritabanından alır.
        public IActionResult Index()
        {
            var kategori = _context.Kategori.ToList();
            ViewBag.kategori = kategori;
            return View();
        }

        [HttpPost]
        public IActionResult Schedule(string kategori, string selectedDate)
        {
            return RedirectToAction("Index", "Randevu", new { kategori=kategori , selectedDate=selectedDate });
          

        }
    }
}
