namespace SIM.Models
{
    public class BaseEntity
    {
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime? ModifiedDate { get; set; }  
        public DateTime? DeletedDate { get; set; }  
        public bool IsActive { get; set; } = true;
    }
}
