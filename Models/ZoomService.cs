
using Microsoft.Extensions.Options;
using reservatione.Models;
using reservatione.Services;
using System.Diagnostics;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace reservatione.Services
{
    public class ZoomService : IZoomService
    {
        private readonly HttpClient _httpClient;
        private readonly ZoomApiSettings _zoomSettings;
        private string? _cachedToken;
        private DateTime _tokenExpiry;

        public ZoomService(HttpClient httpClient, IOptions<ZoomApiSettings> zoomSettings)
        {
            _httpClient = httpClient;
            _zoomSettings = zoomSettings.Value;
        }

        public async Task<string?> CreateMeetingAsync(string topic, DateTime startTime, int durationInHours)
        {
            try
            {
                Debug.WriteLine("=== ZOOM TOPLANTI OLUŞTURMA BAŞLADI ===");
                Debug.WriteLine($"Topic: {topic}");
                Debug.WriteLine($"Start Time: {startTime}");
                Debug.WriteLine($"Duration: {durationInHours} hours");

                var accessToken = await GetAccessTokenAsync();
                if (string.IsNullOrEmpty(accessToken))
                {
                    Debug.WriteLine(" Access Token alınamadı!");
                    return null;
                }

                Debug.WriteLine("Access Token başarıyla alındı");

                using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.zoom.us/v2/users/me/meetings");
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

                var meetingObject = new
                {
                    topic = topic,
                    type = 2,
                    start_time = startTime.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ"),
                    duration = durationInHours * 60,
                    timezone = "Europe/Istanbul",
                    settings = new
                    {
                        join_before_host = true,
                        host_video = true,
                        participant_video = true,
                        mute_upon_entry = true,
                        waiting_room = false
                    }
                };

                var jsonContent = JsonSerializer.Serialize(meetingObject);
                Debug.WriteLine($" Meeting Request JSON: {jsonContent}");

                request.Content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                var response = await _httpClient.SendAsync(request);
                var responseContent = await response.Content.ReadAsStringAsync();

                Debug.WriteLine($" Response Status: {response.StatusCode}");
                Debug.WriteLine($" Response Content: {responseContent}");

                if (response.IsSuccessStatusCode)
                {
                    using var doc = JsonDocument.Parse(responseContent);
                    var joinUrl = doc.RootElement.GetProperty("join_url").GetString();

                    Debug.WriteLine($" Zoom Meeting Oluşturuldu: {joinUrl}");
                    return joinUrl;
                }
                else
                {
                    Debug.WriteLine($" Meeting Oluşturma Hatası: {response.StatusCode}");
                    Debug.WriteLine($" Hata Detayı: {responseContent}");
                    return null;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($" ZOOM SERVİS HATASI: {ex.Message}");
                Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
                return null;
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

        public Task<string?> CreateMeetingAsync(string topic, DateTime startTime, int durationInHours, string timeZone)
        {
            throw new NotImplementedException();
        }

        private async Task<string?> GetAccessTokenAsync()
        {
            try
            {
                Debug.WriteLine("=== ACCESS TOKEN ALMA BAŞLADI ===");

                // Cache kontrolü
                if (!string.IsNullOrEmpty(_cachedToken) && _tokenExpiry > DateTime.UtcNow.AddMinutes(5))
                {
                    Debug.WriteLine(" Cached token kullanılıyor");
                    return _cachedToken;
                }

                // API anahtarlarını kontrol et
                Debug.WriteLine($" Account ID: '{_zoomSettings.AccountId}'");
                Debug.WriteLine($" Client ID: '{_zoomSettings.ClientId}'");
                Debug.WriteLine($" Client Secret: '{(_zoomSettings.ClientSecret?.Length > 0 ? "***MEVCUT***" : "BOŞ")}'");

                if (string.IsNullOrWhiteSpace(_zoomSettings.AccountId) ||
                    string.IsNullOrWhiteSpace(_zoomSettings.ClientId) ||
                    string.IsNullOrWhiteSpace(_zoomSettings.ClientSecret))
                {
                    Debug.WriteLine(" API anahtarları eksik!");
                    return null;
                }

                // Base64 encoding
                var credentials = $"{_zoomSettings.ClientId}:{_zoomSettings.ClientSecret}";
                var authHeader = Convert.ToBase64String(Encoding.UTF8.GetBytes(credentials));

                Debug.WriteLine($" Auth Header Created: Basic {authHeader.Substring(0, Math.Min(20, authHeader.Length))}...");

                // Token request URL
                var tokenUrl = $"https://zoom.us/oauth/token?grant_type=account_credentials&account_id={_zoomSettings.AccountId}";
                Debug.WriteLine($" Token URL: {tokenUrl}");

                using var request = new HttpRequestMessage(HttpMethod.Post, tokenUrl);
                request.Headers.Authorization = new AuthenticationHeaderValue("Basic", authHeader);
                request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                Debug.WriteLine(" Token isteği gönderiliyor...");
                var response = await _httpClient.SendAsync(request);
                var responseBody = await response.Content.ReadAsStringAsync();

                Debug.WriteLine($" Token Response Status: {response.StatusCode}");
                Debug.WriteLine($" Token Response Headers: {string.Join(", ", response.Headers.Select(h => $"{h.Key}={string.Join(",", h.Value)}"))}");
                Debug.WriteLine($" Token Response Body: {responseBody}");

                if (response.IsSuccessStatusCode)
                {
                    using var doc = JsonDocument.Parse(responseBody);
                    _cachedToken = doc.RootElement.GetProperty("access_token").GetString();
                    var expiresIn = doc.RootElement.GetProperty("expires_in").GetInt32();
                    _tokenExpiry = DateTime.UtcNow.AddSeconds(expiresIn - 300);

                    Debug.WriteLine($" Token başarıyla alındı! Expires in: {expiresIn} seconds");
                    Debug.WriteLine($" Token: {_cachedToken?.Substring(0, Math.Min(20, _cachedToken.Length))}...");
                    return _cachedToken;
                }
                else
                {
                    Debug.WriteLine($" TOKEN ALMA HATASI: {response.StatusCode}");
                    Debug.WriteLine($" HATA MESAJI: {responseBody}");

                    // Yaygın hataları analiz
                    if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                    {
                        Debug.WriteLine(" 400 Bad Request - Muhtemel sebepler:");
                        Debug.WriteLine("   - Account ID yanlış");
                        Debug.WriteLine("   - Client ID yanlış");
                        Debug.WriteLine("   - Client Secret yanlış");
                        Debug.WriteLine("   - App tipi Server-to-Server OAuth değil");
                        Debug.WriteLine("   - App henüz aktifleştirilmemiş");
                    }
                    else if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    {
                        Debug.WriteLine(" 401 Unauthorized - Client ID/Secret kombinasyonu yanlış");
                    }

                    return null;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($" TOKEN ALMA EXCEPTİON: {ex.Message}");
                Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
                return null;
            }
        }
    }
}