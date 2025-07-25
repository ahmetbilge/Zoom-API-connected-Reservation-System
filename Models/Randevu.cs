using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace reservation.Models
{
    
    public class Randevu
    {
       
        public int Id { get; set; }
        public string Isim { get; set; }
        public string SoyIsim { get; set; }
        public DateTime Tarih { get; set; }
        public TimeSpan SaatBaslangic { get; set; }
        public TimeSpan SaatBitis { get; set; }

        public int KategoriId { get; set; }

        [ForeignKey("KategoriId")]
        public Kategori Kategori { get; set; }
    }
}
