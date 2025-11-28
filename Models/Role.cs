using System.ComponentModel.DataAnnotations;

namespace Ecom_Book.Models
{
    public class Role
    {
        public int Id { get; set; }
        [Required]
        [Display(Name ="Role")]
        public string RoleName { get; set; }
    }
}
