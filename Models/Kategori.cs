using System.ComponentModel.DataAnnotations;

namespace reservation.Models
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