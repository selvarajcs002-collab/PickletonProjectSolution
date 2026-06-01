namespace PickleonProjectSolution.User.Models
{
    public class NotificationDto
    {
        public int NotificationId { get; set; }
        public int UserId { get; set; }
        public int ActorUserId { get; set; }
        public string Type { get; set; } = string.Empty;
        public string? Message { get; set; }
        public int? ReferenceId { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }

        // Joined from UserProfiles
        public string ActorName { get; set; } = "Unknown";
        public string? ActorAvatar { get; set; }
    }

    public class NotificationCountResponse
    {
        public int UnreadCount { get; set; }
    }

    public class CreateNotificationRequest
    {
        public int UserId { get; set; }
        public int ActorUserId { get; set; }
        public string Type { get; set; } = string.Empty;
        public string? Message { get; set; }
        public int? ReferenceId { get; set; }
    }
}
