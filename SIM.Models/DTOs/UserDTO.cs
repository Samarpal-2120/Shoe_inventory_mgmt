using System.ComponentModel.DataAnnotations;

namespace SIM.Models.DTOs
{
    public class UserDTO : BaseDTO
    {
        public Guid UserId { get; set; }
        public required string FullName { get; set; }
        [Required]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public required string Email { get; set; }
        public required string Password { get; set; }
    }

    public class ReadUserDTO  
    {
        public Guid UserId { get; set; }
        public required string FullName { get; set; }
        public required string Email { get; set; }
        public required string Password { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsActive { get; set; }
    }
}
