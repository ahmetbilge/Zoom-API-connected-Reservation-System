using Microsoft.AspNetCore.Mvc;
using reservation.Models;
using System.Linq;

namespace reservation.Controllers
{
    public class RandevuController : Controller
    {
        private readonly AppDbContext _context;

        public RandevuController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Schedule(string kategori, string selectedDate)
        {
            //if (string.IsNullOrEmpty(kategori) || string.IsNullOrEmpty(selectedDate))
            //{
            //    TempData["Error"] = "Kategori veya tarih seçilmedi.";
            //    return RedirectToAction("Schedule", "Randevu");
            //}

            //ViewBag.Kategori = kategori;
            //ViewBag.Tarih = selectedDate;

            //var doluSaatler = GetOccupiedSlots(kategori, selectedDate);
            //ViewBag.DoluSaatler = doluSaatler;
            ViewBag.Kategori = kategori ?? "";
            ViewBag.Tarih=selectedDate ?? DateTime.Now.ToString("yyyy-MM-dd");
            var doluSaatler=new List<string>();
            if(!string.IsNullOrEmpty(kategori) && !string.IsNullOrEmpty(selectedDate))
            {
                doluSaatler = GetOccupiedSlots(kategori, selectedDate);
            }
            ViewBag.DoluSaatler = doluSaatler;
            return View();
        }

        [HttpPost]
        public IActionResult SaveReservation(string Kategori, string Tarih, string SaatBasla, string SaatBitis, string Ad, string Soyad)
        {
            try
            {
                if (string.IsNullOrEmpty(Ad) || string.IsNullOrEmpty(Soyad))
                {
                    TempData["Error"] = "İsim ve Soyisim boş olamaz.";
                    return RedirectToAction("Schedule", new { kategori = Kategori, selectedDate = Tarih });
                }

                if (!TimeSpan.TryParse(SaatBasla, out TimeSpan baslangic) || !TimeSpan.TryParse(SaatBitis, out TimeSpan bitis))
                {
                    TempData["Error"] = "Saat formatı geçersiz.";
                    return RedirectToAction("Schedule", new { kategori = Kategori, selectedDate = Tarih });
                }

                var kategoriEntity = _context.Kategori.FirstOrDefault(k => k.KtgName == Kategori);
                if (kategoriEntity == null)
                {
                    TempData["Error"] = "Kategori bulunamadı.";
                    return RedirectToAction("Schedule", new { kategori = Kategori, selectedDate = Tarih });
                }

                var randevu = new Randevu
                {
                    Isim = Ad,
                    SoyIsim = Soyad,
                    Tarih = DateTime.Parse(Tarih),
                    SaatBaslangic = baslangic,
                    SaatBitis = bitis,
                    KategoriId = kategoriEntity.Id
                };

                _context.Randevu.Add(randevu);
                _context.SaveChanges();

                TempData["Message"] = "Rezervasyon başarıyla oluşturuldu.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Rezervasyon kaydedilirken bir hata oluştu: " + (ex.InnerException?.Message ?? ex.Message);
            }

            return RedirectToAction("Schedule", new { kategori = Kategori, selectedDate = Tarih });
        }


        private List<string> GetOccupiedSlots(string kategori, string tarih)
        {
            try
            {
                var kategoriEntity = _context.Kategori.FirstOrDefault(k => k.KtgName == kategori);
                if (kategoriEntity == null) return new List<string>();

                var selectedDate = DateTime.Parse(tarih);

                return _context.Randevu
                    .Where(r => r.KategoriId == kategoriEntity.Id && r.Tarih.Date == selectedDate.Date)
                    .Select(r => r.SaatBaslangic.ToString(@"hh\:mm"))
                    .ToList();
            }
            catch
            {
                return new List<string>();
            }
        }
    }
}
