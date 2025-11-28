using System.ComponentModel.DataAnnotations;

namespace Ecom_Book.Models.Authentication
{
    public class Login
    {
        [Required]
        [Display(Name ="Email ID")]
        public string EmailId { get; set; }
        [Required]
        public string Password { get; set; }
    }
}
