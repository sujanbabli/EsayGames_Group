namespace EasyGames.Models
{
    /// <summary>
    /// Represents a direct message or notification sent to a user.
    /// </summary>
    public class Message
    {
        public int Id { get; set; }

        public string UserId { get; set; } = null!;
        public ApplicationUser? User { get; set; }

        public string Subject { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;

        public DateTime SentUtc { get; set; } = DateTime.UtcNow;
        public bool IsRead { get; set; } = false;
    }
}
