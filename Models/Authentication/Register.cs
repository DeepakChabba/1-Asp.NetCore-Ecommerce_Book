using System.ComponentModel.DataAnnotations;

namespace Ecom_Book.Models.Authentication
{
    public class Register
    {
        [Required]
        [Display(Name ="First Name")]
        public string FirstName { get; set; }

        [Display(Name="Last Name")]
        public string? LastName { get; set; }
        [Required]
        [Display(Name = "Email ID")]
        [EmailAddress(ErrorMessage = "Invalid Email Address formate")]
        public string EmailId { get; set; }

        [Required]
        [Display(Name = "Mobile Number")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Mobile Number must be exactly 10 digits.")]
        public string PhoneNumber { get; set; }

        [Required]
        public string Gender { get; set; }
        
        [Required]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{6,}$",
         ErrorMessage = "Password must be at least 6 characters long and contain at least one uppercase letter, one lowercase letter, and one number.")
        ]
        public string Password { get; set; }

        [Required]
        [Display(Name ="Confirm Password")]
        [Compare("Password",ErrorMessage ="Password dont Match")]
        public string ConfirmPassword { get; set; }

    }
}
