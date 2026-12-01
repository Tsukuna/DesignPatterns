using System.Net;
using System.Net.Mail;
using StrategyPattern.Interfaces;
using StrategyPattern.Models;
using StrategyPattern.Shared;

namespace StrategyPattern.Providers
{
    public class EmailNotificationProvider : INotificationProvider
    {
        private readonly IConfiguration _configuration;

        public EmailNotificationProvider(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public NotificationType Type => NotificationType.Email;

        public async Task<NotificationResult> SendAsync(NotificationMessage message)
        {
            try
            {
                var email = _configuration["Gmail:Email"] ?? "";
                var appPassword = _configuration["Gmail:AppPassword"] ?? "";
                var host = _configuration["Gmail:Host"] ?? "smtp.gmail.com";
                var port = int.TryParse(_configuration["Gmail:Port"], out var p) ? p : 587;

                using var client = new SmtpClient(host, port)
                {
                    Credentials = new NetworkCredential(email, appPassword),
                    EnableSsl = true
                };

                using var mailMessage = new MailMessage
                {
                    From = new MailAddress(email),
                    Subject = message.Subject,
                    Body = message.Body,
                    IsBodyHtml = false
                };
                mailMessage.To.Add(message.To);

                await client.SendMailAsync(mailMessage);

                return new NotificationResult
                {
                    Success = true,
                    Message = $"Email sent to {message.To}"
                };
            }
            catch (Exception ex)
            {
                return new NotificationResult
                {
                    Success = false,
                    Message = $"Failed to send email: {ex.Message}"
                };
            }
        }
    }
}

