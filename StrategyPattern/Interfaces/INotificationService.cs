using StrategyPattern.Models;

namespace StrategyPattern.Interfaces
{
    public interface INotificationService
    {
        Task<NotificationResult> SendNotificationAsync(NotificationMessage message);
    }
}
