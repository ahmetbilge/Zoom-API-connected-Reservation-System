using reservatione.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace reservatione.Models
{
    
    public class Randevu
    {
       
        public int Id { get; set; }
        public string? Isim { get; set; } = "";
        public string ?SoyIsim { get; set; } = "";

        [Required(ErrorMessage = "Email adresi gereklidir")]
        [EmailAddress(ErrorMessage = "Geçerli bir email adresi giriniz")]
        public string Email { get; set; } = "";

        public DateTime Tarih { get; set; }
        public TimeSpan SaatBaslangic { get; set; }
        public TimeSpan SaatBitis { get; set; }

        public int KategoriId { get; set; }

        [ForeignKey("KategoriId")]
        public Kategori Kategori { get; set; }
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