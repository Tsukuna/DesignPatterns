using StrategyPattern.Models;
using StrategyPattern.Shared;

namespace StrategyPattern.Interfaces
{
    public interface INotificationProvider
    {
        NotificationType Type { get; } 
        Task<NotificationResult> SendAsync(NotificationMessage message);
    }
}
