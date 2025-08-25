using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using reservatione.Models;
using reservatione.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks; // Asenkron işlemler

namespace reservatione.Controllers
{
    /*
 * Proje Adı: [Zoom API-connected reservation ]
 * Açıklama: [Proje eşzamanlı olarak yurt dışından ve tr den randevu almaya uygun olarak saat dilimleride belirlenerek zoom entegre edilerek toplantı maili oluşturmaktadı ]
 * Geliştirici: Ahmet Bilge
 * İletişim: bgeahmet2@gmail.com
 * Başlangıç Tarihi: [Projenin Başlangıç Tarihi:01/07/2025]
 * Başlangıç Tarihi: [Projenin Bitiş Tarihi:26/08/2025]
 * Versiyon: 1.0
 */
    public class RandevuController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IEmailService _emailService; // E-posta servisi eklendi
        private readonly IZoomService _zoomService; // Zoom servisi eklendi
        public RandevuController(AppDbContext context, IEmailService emailService, IZoomService zoomService)
        {
            _context = context;
            _emailService = emailService;
            _zoomService = zoomService;
        }

        [HttpGet]
        public IActionResult MusaitlikKontrolEt(string selectedDate, int sureSaat)
        {
            if (string.IsNullOrEmpty(selectedDate) || sureSaat <= 0)
            {
                return Json(new { success = false, message = "Lütfen geçerli bir tarih ve kategori seçin." });
            }

            // --- YENİ KONTROL LOGİĞİ ---

            // 1. Mesai saatlerini ve o günkü dolu saatleri alalım.
            const int mesaiBaslangicSaati = 8;  // Sabah 08:00
            const int mesaiBitisSaati = 17;     // Akşam 17:00 (Son randevu başlangıcı 16:00)
            int toplamMesaiSaati = mesaiBitisSaati - mesaiBaslangicSaati; // Toplam 9 saatlik mesai

            var doluSaatlerListesi = GetOccupiedSlots(selectedDate);

            // 2. Günün tamamen dolu olup olmadığını kontrol et.
            // Eğer dolu saat sayısı, toplam mesai saatine eşit veya fazlaysa, o gün tamamen doludur.
            if (doluSaatlerListesi.Count >= toplamMesaiSaati)
            {
                // Kullanıcıya özel "Tamamen Dolu" mesajını döndür.
                return Json(new
                {
                    success = false,
                    // İSTEDİĞİN ÖZEL MESAJ
                    message = "Seçtiğiniz tarih tamamen doludur. Lütfen başka bir gün seçiniz."
                });
            }

            // 3. Gün tamamen dolu değilse, bu kez istenen süre kadar ardışık boşluk olup olmadığını kontrol et.
            bool ardardaYerVarMi = IsGunMusaitMi(selectedDate, sureSaat, doluSaatlerListesi);

            if (ardardaYerVarMi)
            {
                // Her şey yolundaysa, başarıyla devam et.
                return Json(new { success = true });
            }
            else
            {
                // Yeterli ardışık boşluk yoksa, standart hata mesajını döndür.
                return Json(new
                {
                    success = false,
                    message = $"Seçtiğiniz tarihte {sureSaat} saatlik ardışık boş bir zaman dilimi bulunmamaktadır. Lütfen başka bir tarih deneyin."
                });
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





        // --- BASİTLEŞTİRİLMİŞ SCHEDULE METODU ---
        // Artık müsaitlik kontrolü burada yapılmıyor, çünkü bu kontrol bir önceki adımda JS ile yapıldı.
        public IActionResult Schedule(string kategori, string selectedDate)
        {
            if (string.IsNullOrEmpty(kategori) || string.IsNullOrEmpty(selectedDate))
            {
                TempData["Error"] = "Lütfen önce kategori ve tarih seçiniz.";
                return RedirectToAction("Index", "Kategori");
            }

            var kategoriEntity = _context.Kategori.FirstOrDefault(k => k.KtgName == kategori);
            if (kategoriEntity == null)
            {
                TempData["Error"] = "Geçersiz bir kategori seçildi.";
                return RedirectToAction("Index", "Kategori");
            }

            ViewBag.Kategori = kategori;
            ViewBag.Tarih = DateTime.Parse(selectedDate).ToString("dd MMMM yyyy");
            ViewBag.RawTarih = selectedDate;
            ViewBag.EgitimSuresi = kategoriEntity.SureSaat;

            var doluSaatler = GetOccupiedSlots(selectedDate);
            ViewBag.DoluSaatler = doluSaatler;

            return View();
        }


        // --- MANTIK HATASI DÜZELTİLMİŞ YARDIMCI METOT ---
        private bool IsGunMusaitMi(string tarih, int gerekenSure, List<string> doluSaatlerListesi = null)
        {
            if (doluSaatlerListesi == null)
            {
                doluSaatlerListesi = GetOccupiedSlots(tarih);
            }

            const int mesaiBaslangicSaati = 8;
            const int mesaiBitisSaati = 18;
            var doluSaatler = new HashSet<TimeSpan>(doluSaatlerListesi.Select(TimeSpan.Parse));

            for (int saat = mesaiBaslangicSaati; saat <= mesaiBitisSaati - gerekenSure; saat++)
            {
                bool blokMusait = true;
                for (int i = 0; i < gerekenSure; i++)
                {
                    var kontrolSaati = new TimeSpan(saat + i, 0, 0);
                    if (doluSaatler.Contains(kontrolSaati))
                    {
                        blokMusait = false;
                        break;
                    }
                }
                if (blokMusait)
                {
                    return true;
                }
            }
            return false;
        }

        [HttpPost]
        public async Task<IActionResult> SaveReservation(string Kategori, string Tarih, string Email, string SaatBasla, string Ad, string Soyad)
        {
            // Bu metodun içeriği aynı kalabilir, değişiklik yapmaya gerek yok.
            // ... (mevcut kodunuz)

            // Giriş verilerinin kontrolü
            if (string.IsNullOrEmpty(Ad) || string.IsNullOrEmpty(Soyad) || string.IsNullOrEmpty(Email) || !TimeSpan.TryParse(SaatBasla, out _))
            {
                TempData["Error"] = "Lütfen tüm alanları doğru bir şekilde doldurun.";
                return RedirectToAction("Schedule", new { kategori = Kategori, selectedDate = Tarih });
            }

            // Kategori var mı kontrol et
            var kategoriEntity = _context.Kategori.FirstOrDefault(k => k.KtgName == Kategori);
            if (kategoriEntity == null)
            {
                TempData["Error"] = "Geçersiz bir kategori seçildi.";
                return RedirectToAction("Index", "Kategori");
            }

            try
            {
                TimeSpan baslangic = TimeSpan.Parse(SaatBasla);
                TimeSpan bitis = baslangic.Add(TimeSpan.FromHours(kategoriEntity.SureSaat));

                var randevu = new Randevu
                {
                    Isim = Ad,
                    SoyIsim = Soyad,
                    Email = Email.Trim().ToLower(),
                    Tarih = DateTime.Parse(Tarih),
                    SaatBaslangic = baslangic,
                    SaatBitis = bitis,
                    KategoriId = kategoriEntity.Id
                };

                _context.Randevu.Add(randevu);
                await _context.SaveChangesAsync();

                DateTime meetingStartTime = randevu.Tarih.Date.Add(randevu.SaatBaslangic);

                string? zoomLink = await _zoomService.CreateMeetingAsync(
                    topic: $"{randevu.Isim} {randevu.SoyIsim} - {kategoriEntity.KtgName} Eğitimi",
                    startTime: meetingStartTime,
                    durationInHours: kategoriEntity.SureSaat
                );

                if (!string.IsNullOrEmpty(zoomLink))
                {
                    await _emailService.SendMeetingEmailAsync(
                        toMail: randevu.Email,
                        peopleName: randevu.Isim,
                        categoryName: Kategori,
                        meetingTime: meetingStartTime,
                        zoomLink: zoomLink
                    );

                    TempData["Message"] = "Rezervasyon ve Zoom toplantısı başarıyla oluşturuldu. Davet e-postası gönderildi.";
                }
                else
                {
                    TempData["Error"] = "Rezervasyonunuz kaydedildi ancak Zoom toplantısı oluşturulurken bir hata oluştu. Lütfen yönetici ile iletişime geçin.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Rezervasyon kaydedilirken beklenmedik bir hata oluştu: " + ex.Message;
            }

            return RedirectToAction("Schedule", new { kategori = Kategori, selectedDate = Tarih });
        }

        private List<string> GetOccupiedSlots(string tarih)
        {
            // Bu metodun içeriği aynı kalabilir, değişiklik yapmaya gerek yok.
            // ... (mevcut kodunuz)
            try
            {
                var selectedDate = DateTime.Parse(tarih);
                var occupiedSlots = new HashSet<string>();

                var appointmentsForDay = _context.Randevu
                    .Where(r => r.Tarih.Date == selectedDate.Date)
                    .Select(r => new { r.SaatBaslangic, r.SaatBitis })
                    .ToList();

                foreach (var randevu in appointmentsForDay)
                {
                    int baslangicSaati = randevu.SaatBaslangic.Hours;
                    int bitisSaati = randevu.SaatBitis.Hours;

                    for (int saat = baslangicSaati; saat < bitisSaati; saat++)
                    {
                        occupiedSlots.Add(new TimeSpan(saat, 0, 0).ToString(@"hh\:mm"));
                    }
                }

                return occupiedSlots.ToList();
            }
            catch (Exception ex)
            {
                return new List<string>();
            }
        }
    }
}