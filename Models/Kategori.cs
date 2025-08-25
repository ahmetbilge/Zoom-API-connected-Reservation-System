
using reservatione.Models;
using System.ComponentModel.DataAnnotations;

namespace reservatione.Models
{
    public class Kategori
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string KtgName { get; set; } = string.Empty;
        public int SureSaat { get; set; } = 1;

        public virtual ICollection<Randevu> Randevu { get; set; } = new List<Randevu>();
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