using System.ComponentModel.DataAnnotations;

namespace EasyGames.Models
{
    /// <summary>
    /// Used for sending promotional or tier-based email campaigns.
    /// </summary>
    public class EmailGroup
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = default!;

        [StringLength(300)]
        public string? Description { get; set; }

        public ICollection<ApplicationUser> Members { get; set; } = new List<ApplicationUser>();
    }
}
