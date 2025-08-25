using Microsoft.EntityFrameworkCore;
using reservatione.Models;

namespace reservatione.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Randevu> Randevu { get; set; }
        public DbSet<Kategori> Kategori { get; set; }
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