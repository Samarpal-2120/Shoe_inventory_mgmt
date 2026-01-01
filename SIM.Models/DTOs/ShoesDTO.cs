namespace SIM.Models.DTOs
{
    public class ShoesDTO : BaseDTO
    {
        public Guid ShoeId { get; set; }
        public required string ShoeName { get; set; }
        public required string ShoeType { get; set; }
        public required List<VariantDTO> Variants { get; set; }
    }

    public class ReadShoesDTO 
    {
        public Guid ShoeId { get; set; }
        public required string ShoeName { get; set; }
        public required string ShoeType { get; set; }
    }

    public class ShoeWithVariantsDTO
    {
        public Guid ShoeId { get; set; }
        public string ShoeName { get; set; }
        public string ShoeType { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool ShoeIsActive { get; set; }
        public Guid VariantId { get; set; }
        public int Size { get; set; }
        public string Color { get; set; }
        public int StockQuantity { get; set; }
        public decimal Price { get; set; }
        public bool VariantIsActive { get; set; }
    }
}
