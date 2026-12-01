using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using StrategyPattern.Interfaces;
using StrategyPattern.Models;
using StrategyPattern.Shared;

namespace StrategyPattern.Providers
{
    public class FirebaseNotificationProvider : INotificationProvider
    {
        public NotificationType Type => NotificationType.Firebase;

        public async Task<NotificationResult> SendAsync(NotificationMessage message)
        {
            try
            {
                if (FirebaseApp.DefaultInstance == null)
                {
                    return new NotificationResult
                    {
                        Success = false,
                        Message = "Firebase is not initialized. Ensure a valid service account JSON file is configured."
                    };
                }

                var fcmMessage = new Message
                {
                    Token = message.To,
                    Notification = new Notification
                    {
                        Title = message.Subject,
                        Body = message.Body
                    }
                };

                var response = await FirebaseMessaging.DefaultInstance.SendAsync(fcmMessage);

                return new NotificationResult
                {
                    Success = true,
                    Message = $"Firebase notification sent successfully. Message ID: {response}"
                };
            }
            catch (FirebaseMessagingException ex)
            {
                return new NotificationResult
                {
                    Success = false,
                    Message = $"Firebase error ({ex.MessagingErrorCode?.ToString() ?? ex.ErrorCode.ToString()}): {ex.Message}"
                };
            }
            catch (Exception ex)
            {
                return new NotificationResult
                {
                    Success = false,
                    Message = $"Failed to send Firebase notification: {ex.Message}"
                };
            }
        }
    }
}
