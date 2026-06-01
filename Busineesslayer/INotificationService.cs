using PickleonProjectSolution.User.Models;

namespace PickleonProjectSolution.Busineesslayer
{
    public interface INotificationService
    {
        Task<List<NotificationDto>> GetNotificationsAsync(int userId);
        Task<int> GetUnreadCountAsync(int userId);
        Task MarkAllReadAsync(int userId);
        Task CreateNotificationAsync(CreateNotificationRequest request);
    }
}
