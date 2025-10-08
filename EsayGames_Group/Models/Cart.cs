using EsayGames_Group.Models;
using System.ComponentModel.DataAnnotations;

namespace EasyGames.Models
{
    /// <summary>
    /// Represents an active shopping cart for a user.
    /// </summary>
    public class Cart
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = default!;
        public ApplicationUser User { get; set; } = default!;

        public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;

        public ICollection<CartItem> Items { get; set; } = new List<CartItem>();
    }
}
