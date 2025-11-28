using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ecom_Book.Models
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }
        [Required]
        public string Title { get; set; }
        [Required]
        public string Author { get; set; }
        public string Language { get; set; }
        
        public string? ImageUrl { get; set; }
       
        [Required]
        public int ListPrice { get; set; }
        [Required]
        public double Price { get; set; }
        [Display(Name =" Category")]
        public int CategoryId { get; set; }
        [ForeignKey("CategoryId")]
        public Category? Category { get; set; }
        [NotMapped]
        public IEnumerable<SelectListItem> CategoryList;
        

    }
}
