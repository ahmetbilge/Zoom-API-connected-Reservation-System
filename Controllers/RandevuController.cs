//using Microsoft.AspNetCore.Mvc;
//using reservation.Models;
//using System.Linq;

//namespace reservation.Controllers
//{
//    public class RandevuController : Controller
//    {
//        private readonly AppDbContext _context;

//        public RandevuController(AppDbContext context)
//        {
//            _context = context;
//        }




//        public IActionResult Schedule(string kategori, string selectedDate)
//        {
//            //if (string.IsNullOrEmpty(kategori) || string.IsNullOrEmpty(selectedDate))
//            //{
//            //    TempData["Error"] = "Kategori veya tarih seçilmedi.";
//            //    return RedirectToAction("Schedule", "Randevu");
//            //}

//            //ViewBag.Kategori = kategori;
//            //ViewBag.Tarih = selectedDate;

//            //var doluSaatler = GetOccupiedSlots(kategori, selectedDate);
//            //ViewBag.DoluSaatler = doluSaatler;
//            // 1.ADIM: Eğer kategori veya tarih seçilmeden bu sayfaya gelinirse,
//    // kullanıcıyı bir hata mesajıyla ana kategori seçme sayfasına geri yolla.
//    if (string.IsNullOrEmpty(kategori) || string.IsNullOrEmpty(selectedDate))
//            {
//                // TempData, bir sonraki sayfaya tek seferlik mesaj taşır.
//                TempData["Error"] = "Lütfen önce kategori ve tarih seçiniz.";
//                // Kullanıcıyı kategori seçimi yapılan sayfaya yönlendir.
//                // Controller adını doğru yazdığınızdan emin olun, 'Kategori' olduğunu varsayıyorum.
//                return RedirectToAction("Index", "Kategori");
//            }

//            // 2. ADIM: Veriler doğru geldiyse, ViewBag'leri doldur.
//            // Tarihin formatını daha okunabilir yapalım (ör: 29 Temmuz 2025).
//            ViewBag.Kategori = kategori;
//            ViewBag.Tarih = DateTime.Parse(selectedDate).ToString("dd MMMM yyyy");
//            ViewBag.RawTarih = selectedDate; // Form'da kullanmak için orijinal formatı da saklayalım.

//            // 3. ADIM: Kategori ve tarihe göre dolu saatleri getir.
//            var doluSaatler = GetOccupiedSlots(kategori, selectedDate);
//            ViewBag.DoluSaatler = doluSaatler;

//            return View();
//        }

//        [HttpPost]
//        public IActionResult SaveReservation(string Kategori, string Tarih, string SaatBasla, string SaatBitis, string Ad, string Soyad)
//        {


//            try
//            {

//                if (string.IsNullOrEmpty(Ad) || string.IsNullOrEmpty(Soyad))
//                {
//                    TempData["Error"] = "İsim ve Soyisim boş olamaz.";
//                    return RedirectToAction("Schedule", new { kategori = Kategori, selectedDate = Tarih });
//                }

//                if (!TimeSpan.TryParse(SaatBasla, out TimeSpan baslangic) || !TimeSpan.TryParse(SaatBitis, out TimeSpan bitis))
//                {
//                    TempData["Error"] = "Saat formatı geçersiz.";
//                    return RedirectToAction("Schedule", new { kategori = Kategori, selectedDate = Tarih });
//                }


//                if (baslangic >= bitis)
//                {
//                    TempData["Error"] = "Başlangıç saati, bitiş saatinden önce olmalıdır.";
//                    return RedirectToAction("Schedule", new { kategori = Kategori, selectedDate = Tarih });
//                }

//                var kategoriEntity = _context.Kategori.FirstOrDefault(k => k.KtgName == Kategori);
//                if (kategoriEntity == null)
//                {
//                    TempData["Error"] = "Kategori bulunamadı.";
//                    return RedirectToAction("Schedule", new { kategori = Kategori, selectedDate = Tarih });
//                }

//                var randevu = new Randevu
//                {
//                    Isim = Ad,
//                    SoyIsim = Soyad,
//                    Tarih = DateTime.Parse(Tarih),
//                    SaatBaslangic = baslangic,
//                    SaatBitis = bitis,
//                    KategoriId = kategoriEntity.Id
//                };

//                _context.Randevu.Add(randevu);
//                _context.SaveChanges();

//                TempData["Message"] = "Rezervasyon başarıyla oluşturuldu.";
//            }
//            catch (Exception ex)
//            {
//                TempData["Error"] = "Rezervasyon kaydedilirken bir hata oluştu: " + (ex.InnerException?.Message ?? ex.Message);
//            }

//            return RedirectToAction("Schedule", new { kategori = Kategori, selectedDate = Tarih });
//        }


//        private List<string> GetOccupiedSlots(string kategori, string tarih)
//        {
//            try
//            {
//                // 1. ADIM: Gelen kategori ismine göre veritabanından doğru kategoriyi bulur.
//                // Bu sayede sorgu sadece o kategoriye ait randevularla sınırlanır.
//                var kategoriEntity = _context.Kategori.FirstOrDefault(k => k.KtgName == kategori);
//                if (kategoriEntity == null) return new List<string>(); // Kategori yoksa boş liste döner.

//                var selectedDate = DateTime.Parse(tarih);

//                // 2. ADIM: Randevu tablosunu filtrelerken hem KategoriId hem de Tarih kullanılır.
//                // İşte "kategoriye özel" filtreleme tam olarak burada yapılıyor.
//                return _context.Randevu
//                    .Where(r => r.KategoriId == kategoriEntity.Id && r.Tarih.Date == selectedDate.Date)
//                    .Select(r => r.SaatBaslangic.ToString(@"hh\:mm")) // Sadece başlangıç saatini "09:00" formatında alır.
//                    .ToList();
//            }
//            catch
//            {
//                // Hata durumunda arayüzün bozulmaması için boş liste döndürülür.
//                return new List<string>();
//            }
//        }
//    }
//}



using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using reservation.Models;
using System.Threading.Tasks; // Asenkron işlemler
using System;
using System.Collections.Generic;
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
            if (string.IsNullOrEmpty(kategori) || string.IsNullOrEmpty(selectedDate))
            {
                TempData["Error"] = "Lütfen önce kategori ve tarih seçiniz.";
                return RedirectToAction("Index", "Kategori");
            }

            // --- YENİ ---
            // Kategoriye ait süreyi veritabanından alıyoruz.
            var kategoriEntity = _context.Kategori.FirstOrDefault(k => k.KtgName == kategori);
            if (kategoriEntity == null)
            {
                TempData["Error"] = "Geçersiz bir kategori seçildi.";
                return RedirectToAction("Index", "Kategori");
            }

            ViewBag.Kategori = kategori;
            ViewBag.Tarih = DateTime.Parse(selectedDate).ToString("dd MMMM yyyy");
            ViewBag.RawTarih = selectedDate;
            ViewBag.EgitimSuresi = kategoriEntity.SureSaat; // Süreyi View'a gönderiyoruz

            var doluSaatler = GetOccupiedSlots(selectedDate);
            ViewBag.DoluSaatler = doluSaatler;

            return View();
        }

        [HttpPost]
        // `SaatBitis` parametresi kaldırıldı ---
        public IActionResult SaveReservation(string Kategori, string Tarih, string Email, string SaatBasla, string Ad, string Soyad)
        {
            try
            {
                if (string.IsNullOrEmpty(Ad) || string.IsNullOrEmpty(Soyad))
                {
                    TempData["Error"] = "İsim ve Soyisim boş olamaz.";
                    return RedirectToAction("Schedule", new { kategori = Kategori, selectedDate = Tarih });
                }

                if (!TimeSpan.TryParse(SaatBasla, out TimeSpan baslangic))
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

                // --- YENİ: Bitiş saati sunucuda hesaplanıyor ---
                TimeSpan bitis = baslangic.Add(TimeSpan.FromHours(kategoriEntity.SureSaat));

                // Güvenlik kontrolü
                if (baslangic >= bitis)
                {
                    TempData["Error"] = "Hesaplanan bitiş saati geçersiz.";

                    return RedirectToAction("Schedule", new { kategori = Kategori, selectedDate = Tarih });
                }

                var randevu = new Randevu
                {
                    Isim = Ad,
                    SoyIsim = Soyad,
                    Email = Email.Trim().ToLower(),
                    Tarih = DateTime.Parse(Tarih),
                    SaatBaslangic = baslangic,
                    SaatBitis = bitis, // Hesaplanan bitiş saati kullanılıyor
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


        //public async Task<IActionResult> SaveReservation(string Kategori, string Tarih, string Email, string SaatBasla, string Ad, string Soyad)
        //{
        //    // Giriş verilerinin kontrolü
        //    if (string.IsNullOrEmpty(Ad) || string.IsNullOrEmpty(Soyad) || string.IsNullOrEmpty(Email) || !TimeSpan.TryParse(SaatBasla, out _))
        //    {
        //        TempData["Error"] = "Lütfen tüm alanları doğru bir şekilde doldurun.";
        //        return RedirectToAction("Schedule", new { kategori = Kategori, selectedDate = Tarih });
        //    }

        //    // Kategori var mı kontrol et
        //    var kategoriEntity = _context.Kategori.FirstOrDefault(k => k.KtgName == Kategori);
        //    if (kategoriEntity == null)
        //    {
        //        TempData["Error"] = "Geçersiz bir kategori seçildi.";
        //        // Kategori yoksa, ana kategori seçme sayfasına yönlendirmek daha mantıklı olabilir.
        //        return RedirectToAction("Index", "Kategori");
        //    }

        //    try
        //    {
        //        TimeSpan baslangic = TimeSpan.Parse(SaatBasla);
        //        TimeSpan bitis = baslangic.Add(TimeSpan.FromHours(kategoriEntity.SureSaat));

        //        // Randevu nesnesini oluştur
        //        var randevu = new Randevu
        //        {
        //            Isim = Ad,
        //            SoyIsim = Soyad,
        //            Email = Email.Trim().ToLower(),
        //            Tarih = DateTime.Parse(Tarih),
        //            SaatBaslangic = baslangic,
        //            SaatBitis = bitis,
        //            KategoriId = kategoriEntity.Id
        //        };

        //        // 1. Randevuyu veritabanına ekle
        //        _context.Randevu.Add(randevu);
        //        await _context.SaveChangesAsync(); // Değişiklikleri veritabanına asenkron olarak kaydet

        //        // --- ZOOM VE E-POSTA ENTEGRASYONU ---

        //        // 2. Toplantı için tam başlangıç zamanını oluştur
        //        DateTime meetingStartTime = randevu.Tarih.Date.Add(randevu.SaatBaslangic);

        //        // 3. Zoom servisini çağırarak toplantıyı oluştur ve katılım linkini al
        //        string? zoomLink = await _zoomService.CreateMeetingAsync(
        //            topic: $"{randevu.Isim} {randevu.SoyIsim} - {Kategori} Eğitimi",
        //            startTime: meetingStartTime,
        //            durationInHours: kategoriEntity.SureSaat
        //        );

        //        if (!string.IsNullOrEmpty(zoomLink))
        //        {
        //            // 4. Zoom linki başarıyla alındıysa, e-posta gönder
        //            await _emailService.SendMeetingEmailAsync(
        //                toEmail: randevu.Email,
        //                studentName: randevu.Isim,
        //                categoryName: Kategori,
        //                meetingTime: meetingStartTime,
        //                zoomLink: zoomLink
        //            );

        //            TempData["Message"] = "Rezervasyon ve Zoom toplantısı başarıyla oluşturuldu. Davet e-postası gönderildi.";
        //        }
        //        else
        //        {
        //            // Zoom'da bir hata olursa kullanıcıyı bilgilendir. Randevu zaten veritabanına kaydedildi.
        //            TempData["Error"] = "Rezervasyonunuz kaydedildi ancak Zoom toplantısı oluşturulurken bir hata oluştu. Lütfen yönetici ile iletişime geçin.";
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        // Beklenmedik bir hata olursa logla ve kullanıcıya genel bir mesaj göster
        //        // Geliştirme aşamasında ex.Message görmek faydalıdır.
        //        TempData["Error"] = "Rezervasyon kaydedilirken beklenmedik bir hata oluştu: " + ex.Message;
        //    }

        //    return RedirectToAction("Schedule", new { kategori = Kategori, selectedDate = Tarih });
        //}







        // *** GÜNCELLENEN METOT BURASI ***
        private List<string> GetOccupiedSlots(string tarih)
        {
            try
            {
                var selectedDate = DateTime.Parse(tarih);
                var occupiedSlots = new HashSet<string>(); // Yinelenen kayıtları önlemek için HashSet kullanıyoruz.

                // O güne ait tüm randevuları başlangıç ve bitiş saatleriyle birlikte alıyoruz.
                var appointmentsForDay = _context.Randevu
                    .Where(r => r.Tarih.Date == selectedDate.Date)
                    .Select(r => new { r.SaatBaslangic, r.SaatBitis })
                    .ToList();

                // Her bir randevu için
                foreach (var randevu in appointmentsForDay)
                {
                    int baslangicSaati = randevu.SaatBaslangic.Hours;
                    int bitisSaati = randevu.SaatBitis.Hours;

                    // Randevunun sürdüğü her bir saat dilimini listeye ekliyoruz.
                    // Örn: 11:00-13:00 ise döngü 11 ve 12 için çalışır.
                    for (int saat = baslangicSaati; saat < bitisSaati; saat++)
                    {
                        occupiedSlots.Add(new TimeSpan(saat, 0, 0).ToString(@"hh\:mm"));
                    }
                }

                return occupiedSlots.ToList(); // Dolu saatlerin tam listesini döndürüyoruz.
            }
            catch (Exception ex) // Hata yönetimi için loglama eklenebilir.
            {
                // Hata durumunda boş liste dönmek güvenlidir.
                return new List<string>();
            }
        }
    }
}