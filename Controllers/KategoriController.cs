using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using reservatione.Models;
using System.Diagnostics;
using System.Linq;

namespace reservatione.Controllers
{
    public class KategoriController : Controller
    {
        // Constructor: Veritabanı bağlamını denetleyiciye enjekte eder.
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

        
    }
}/*
 * Project Name: Zoom API-connected Reservation System
 * Description: This project integrates with the Zoom API to create meeting invitations for appointments. It is designed to handle bookings from different time zones, making it suitable for both international and domestic users.
 * Developer: Ahmet Bilge
 * Contact: bgeahmet2@gmail.com
 * Start Date: 01/07/2025
 * End Date: 26/08/2025
 * Version: 1.0
 */