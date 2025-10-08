using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EasyGames.Models
{
    /// <summary>
    /// Extends ASP.NET Core IdentityUser to include additional profile and business fields.
    /// </summary>
    public class ApplicationUser : IdentityUser
    {
        [StringLength(100)]
        public string? FullName { get; set; }

        [StringLength(200)]
        public string? ShippingAddress { get; set; }

        [StringLength(200)]
        public string? BillingAddress { get; set; }

        // Used for deactivation instead of deletion.
        public bool IsActive { get; set; } = true;

        // Tier ranking based on user’s spending.
        [StringLength(20)]
        public string Tier { get; set; } = "Bronze"; // Bronze, Silver, Gold, Platinum

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalSpent { get; set; } = 0;

        // Indicates if user manages a shop (Owner / Proprietor)
        public bool IsShopOwner { get; set; } = false;

        // Navigation
        public ICollection<Order>? Orders { get; set; }
        public ICollection<Message>? Messages { get; set; }
    }
}
