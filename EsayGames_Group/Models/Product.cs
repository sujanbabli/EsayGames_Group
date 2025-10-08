using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EasyGames.Models
{
    /// <summary>
    /// Represents a product listed by the owner in the main catalog.
    /// </summary>
    public class Product
    {
        public int Id { get; set; }

        [Required, StringLength(160)]
        public string Name { get; set; } = default!;

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        public ProductCategory Category { get; set; }

        [Required, StringLength(40)]
        public string Sku { get; set; } = default!;

        public string? ImageFileName { get; set; }
        public byte[]? ImageData { get; set; }
        public string? ImageContentType { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Range(0, 999999)]
        public decimal Price { get; set; }

        [Range(0, int.MaxValue)]
        public int QuantityOnHand { get; set; }

        public bool IsActive { get; set; } = true;

        // For owner analytics
        [Column(TypeName = "decimal(18,2)")]
        public decimal BuyingPrice { get; set; }

        [StringLength(100)]
        public string? Source { get; set; }

        public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedUtc { get; set; }
    }
}
