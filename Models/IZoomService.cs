namespace reservatione.Services
{
    public interface IZoomService
    {
        Task<string?> CreateMeetingAsync(string topic, DateTime startTime, int durationInHours);
        Task<string?> CreateMeetingAsync(string topic, DateTime startTime, int durationInHours, string timeZone);
    }
}
