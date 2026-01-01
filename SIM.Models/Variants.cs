using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIM.Models
{
    public class Variants : BaseEntity
    {
        [Key]
        public Guid VariantId { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public required decimal Price { get; set; }
        public required string Color { get; set; }
        public required int Size { get; set; }
        public required int StockQuantity { get; set; }
        public Guid ShoeId { get; set; }
        [ForeignKey("ShoeId")]
        public required Shoes Shoe { get; set; }
    }
}
