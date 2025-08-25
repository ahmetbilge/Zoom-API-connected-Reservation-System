
using Microsoft.Extensions.Options;
using reservatione.Models;
using System.Diagnostics;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace reservatione.Services
{
    public class EmailService : IEmailService
    {



        private readonly EmailSettings _emailSettings;

        // Program.cs'de yapılandırdığımız ayarları buraya enjekte ediyoruz.
        public EmailService(IOptions<EmailSettings> emailSettings)
        {
            _emailSettings = emailSettings.Value;
        }


        public async Task SendMeetingEmailAsync(string toEmail, string studentName, string categoryName, DateTime meetingTime, string zoomLink)
        {
            try
            {
                string subject = $"{categoryName} Eğitim Randevunuz Onaylandı!";

                string body = $@"
<html>
<body style='font-family: Arial, sans-serif; color: #333;'>
    <div style='max-width: 600px; margin: 0 auto; padding: 20px;'>
        <h2 style='color: #2c5aa0;'>Merhaba {studentName},</h2>
        
        <p><strong>{categoryName}</strong> kategorisindeki eğitim randevunuz başarıyla oluşturulmuştur.</p>
        
        <div style='background-color: #f5f5f5; padding: 15px; border-radius: 5px; margin: 20px 0;'>
            <h3 style='margin-top: 0; color: #2c5aa0;'>Toplantı Detayları:</h3>
            <p><strong>Tarih:</strong> {meetingTime:dd MMMM yyyy, dddd}</p>
            <p><strong>Saat:</strong> {meetingTime:HH:mm} (Türkiye Saati)</p>
            <p><strong>Kategori:</strong> {categoryName}</p>
        </div>
        
        <div style='text-align: center; margin: 30px 0;'>
            <a href='{zoomLink}' 
               style='background-color: #2c5aa0; color: white; padding: 15px 30px; 
                      text-decoration: none; border-radius: 5px; font-weight: bold;
                      display: inline-block;'>
                🎥 Zoom Toplantısına Katıl
            </a>
        </div>
        
        <div style='border-top: 1px solid #ddd; padding-top: 15px; margin-top: 30px; font-size: 12px; color: #666;'>
            <p><strong>Not:</strong> Toplantıya 5-10 dakika erken katılmanızı öneririz.</p>
            <p>Zoom linki: <a href='{zoomLink}'>{zoomLink}</a></p>
        </div>
        
        <p style='margin-top: 30px;'>İyi dersler!</p>
        <p><strong>Eğitim Rezervasyon Sistemi</strong></p>
    </div>
</body>
</html>";

                // Şimdilik Debug olarak yazdır - gerçek e-posta servisi entegrasyonu için aşağıdaki kodu kullanabilirsiniz
                Debug.WriteLine("=== E-POSTA GÖNDERİLİYOR ===");
                Debug.WriteLine($"Alıcı: {toEmail}");
                Debug.WriteLine($"Konu: {subject}");
                Debug.WriteLine($"Zoom Link: {zoomLink}");
                Debug.WriteLine("===========================");

                
                // GERÇEK E-POSTA GÖNDERİM KODU (Gmail SMTP örneği):
                // appsettings.json'a şunları ekleyin:
                // "EmailSettings": {
                //   "SmtpServer": "smtp.gmail.com",
                //   "SmtpPort": 587,
                //   "SmtpUsername": "your-email@gmail.com",
                //   "SmtpPassword": "your-app-password",
                //   "FromEmail": "your-email@gmail.com",
                //   "FromName": "Eğitim Rezervasyon Sistemi"
                // }

                using var smtpClient = new SmtpClient(_emailSettings.SmtpServer)
                {
                    Port = _emailSettings.SmtpPort,
                    Credentials = new NetworkCredential(_emailSettings.SmtpUsername, _emailSettings.SmtpPassword),
                    EnableSsl = true,
                };

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(_emailSettings.FromEmail,_emailSettings.FromName),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true,
                };

                mailMessage.To.Add(toEmail);
                await smtpClient.SendMailAsync(mailMessage);
                
                Debug.WriteLine($"E-posta başarıyla gönderildi: {toEmail}");
                

                await Task.CompletedTask; // Şimdilik async metot olsun diye
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"E-POSTA GÖNDERME HATASI: {ex.Message}");
                Debug.WriteLine($"STACK TRACE: {ex.StackTrace}");
                throw; // Hatayı yukarı fırlat ki controller'da yakalanabilsin
            }
        }
    }
}