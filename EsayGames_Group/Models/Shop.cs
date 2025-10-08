using EsayGames_Group.Models;
using System.ComponentModel.DataAnnotations;

namespace EasyGames.Models
{
    /// <summary>
    /// Represents a physical shop location managed by a proprietor.
    /// </summary>
    public class Shop
    {
        public int Id { get; set; }

        [Required, StringLength(120)]
        public string Name { get; set; } = default!;

        [StringLength(200)]
        public string Location { get; set; } = default!;

        [Required]
        public string ProprietorId { get; set; } = default!;
        public ApplicationUser Proprietor { get; set; } = default!;

        public ICollection<ShopStock> ShopStocks { get; set; } = new List<ShopStock>();
        public ICollection<ShopSale> ShopSales { get; set; } = new List<ShopSale>();
    }
}
