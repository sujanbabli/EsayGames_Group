namespace EasyGames.Models
{
    /// <summary>
    /// Tracks user’s tier change history (Bronze → Silver → Gold → Platinum).
    /// </summary>
    public class CustomerStatusHistory
    {
        public int Id { get; set; }

        public string UserId { get; set; } = default!;
        public ApplicationUser User { get; set; } = default!;

        public string OldTier { get; set; } = default!;
        public string NewTier { get; set; } = default!;

        public DateTime ChangedDate { get; set; } = DateTime.UtcNow;
    }
}
