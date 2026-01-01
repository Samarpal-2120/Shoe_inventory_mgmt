using System.ComponentModel.DataAnnotations.Schema;

namespace SIM.Models.DTOs
{
    public class VariantDTO : BaseDTO
    {
        public Guid VariantId { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public required decimal Price { get; set; }
        public required string Color { get; set; }
        public required int Size { get; set; }
        public required int StockQuantity { get; set; }
        public Guid ShoeId { get; set; }
    }

    public class GetVariantsDTO : BaseDTO
    {
        public Guid VariantId { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public required decimal Price { get; set; }
        public required string Color { get; set; }
        public required int Size { get; set; }
        public required int StockQuantity { get; set; }
        public Guid ShoeId { get; set; }
        public ReadShoesDTO? Shoe { get; set; }
    }

    public class ReadVariantDTO 
    {
        public Guid VariantId { get; set; }
        public required decimal Price { get; set; }
        public required string Color { get; set; }
        public required int Size { get; set; }
        public required int StockQuantity { get; set; }
        public Guid ShoeId { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsActive { get; set; }
    }
}
