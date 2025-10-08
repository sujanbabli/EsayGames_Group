using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EasyGames.Models
{
    /// <summary>
    /// Stock available in a specific shop (derived from owner inventory).
    /// </summary>
    public class ShopStock
    {
        public int Id { get; set; }

        [Required]
        public int ShopId { get; set; }
        public Shop Shop { get; set; } = default!;

        [Required]
        public int ProductId { get; set; }
        public Product Product { get; set; } = default!;

        [Range(0, int.MaxValue)]
        public int Quantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal SellingPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal BuyingPrice { get; set; }

        [StringLength(100)]
        public string Source { get; set; } = string.Empty;

        [NotMapped]
        public decimal ProfitMargin => SellingPrice - BuyingPrice;
    }
}
