using EsayGames_Group.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EasyGames.Models
{
    /// <summary>
    /// Represents an in-store POS transaction.
    /// </summary>
    public class ShopSale
    {
        public int Id { get; set; }

        public int ShopId { get; set; }
        public Shop Shop { get; set; } = default!;

        public string? CustomerPhone { get; set; }

        public DateTime SaleDate { get; set; } = DateTime.UtcNow;

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        public ICollection<ShopSaleItem> Items { get; set; } = new List<ShopSaleItem>();
    }
}
