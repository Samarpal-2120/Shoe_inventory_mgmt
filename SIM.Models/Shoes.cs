using System.ComponentModel.DataAnnotations;

namespace SIM.Models
{
    public class Shoes : BaseEntity
    {
        [Key]
        public Guid ShoeId { get; set; }
        public required string ShoeName { get; set; }
        public required string ShoeType { get; set; }   // sneakers, boots, formal, sports
        public required ICollection<Variants> Variants { get; set; }
    }
}
