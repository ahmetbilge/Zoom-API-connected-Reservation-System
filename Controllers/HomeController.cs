using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using reservation.Models;

namespace reservation.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly AppDbContext _context;

      
        public HomeController(ILogger<HomeController> logger, AppDbContext context) 
        {
            _context = context;
            _logger = logger;
        }

      /*  public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }
      */
        public IActionResult Index()
        {
            var kategori = _context.Kategori.ToList();
            ViewBag.kategori = kategori;
            
            return View(kategori);
        }

        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult Schedule()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
