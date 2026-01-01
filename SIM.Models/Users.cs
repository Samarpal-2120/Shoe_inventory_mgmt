using System.ComponentModel.DataAnnotations;

namespace SIM.Models
{
    public class Users : BaseEntity
    {
        [Key]
        public Guid UserId { get; set; }
        public required string FullName { get; set; }
        [Required]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public required string Email { get; set; }
        public required string Password { get; set; }
    }
}
