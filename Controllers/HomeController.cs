using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using reservatione.Models;

namespace reservatione.Controllers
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
            
            
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult Schedule()
        {
            var randevular = _context.Randevu
        .Include(u => u.Kategori)
        .ToList();

            return View(randevular);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
/*
 * Project Name: Zoom API-connected Reservation System
 * Description: This project integrates with the Zoom API to create meeting invitations for appointments. It is designed to handle bookings from different time zones, making it suitable for both international and domestic users.
 * Developer: Ahmet Bilge
 * Contact: bgeahmet2@gmail.com
 * Start Date: 01/07/2025
 * End Date: 26/08/2025
 * Version: 1.0
 */