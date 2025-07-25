using Microsoft.EntityFrameworkCore;
using reservation.Models;

namespace reservation.Models
{
    public class AppDbContext : DbContext
    {
        public  AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }


        public DbSet<Randevu> Randevu { get; set; }
        public DbSet<Kategori> Kategori { get; set; }
        

    }



}