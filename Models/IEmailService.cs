namespace reservatione.Services
{
    public interface IEmailService
    {
        Task SendMeetingEmailAsync(string toMail, string peopleName, string categoryName, DateTime meetingTime, string zoomLink);
    }
}
