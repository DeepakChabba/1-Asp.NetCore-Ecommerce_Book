using System.ComponentModel.DataAnnotations;

namespace Ecom_Book.Models.Authentication
{
    public class User
    {
        [Key]
        public int UserId { get; set; }
        [Required]
        public string FirstName { get; set; }
        public string? LastName { get; set; }
        
        
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        
        
        [Required]
        public string PhoneNumber { get; set; }
        
        [Required]
        public string Gender { get; set; }
        
        [Required]
        public string HashPassword { get; set; }
        [Required]
        public string SaltKey { get; set; }

        [Required]
        public int RoleId { get; set; }
        public Role Role { get; set; }
        [Required]
        public bool IsActive { get; set; } = true;
    }
}
