using StrategyPattern.Shared;

namespace StrategyPattern.Models
{
    public class NotificationMessage
    {
        public NotificationType Type { get; set; }
        public string To { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
    }
}
