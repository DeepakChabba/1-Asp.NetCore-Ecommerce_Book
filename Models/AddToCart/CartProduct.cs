using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ecom_Book.Models.AddToCart
{
    public class CartProduct
    {
        [Key]
        public int CartProduct_Id { get; set; }
        public string CartProduct_Title { get; set; }

        public int Product_Id { get; set; }
        [ForeignKey("Product_Id")]
        public Product? Product { get; set; }

        public string CartProduct_Language { get; set; }
        public string CartProduct_ImageUrl { get; set; }
        public int CategoryId { get; set; }
        [ForeignKey("CategoryId")]
        public Category? Category { get; set; }
        public int CartProduct_Quantity { get; set; }
        public double CartProduct_Price { get; set; }
        public int CartId { get; set; }
        [ForeignKey("CartId")]
        public Cart? Cart { get; set; }

        

    }
    public class Cart
    {
        [Key]
        public int Id { get; set; }
        public int User_Id { get; set; }
        public ICollection<CartProduct> cartItem { get; set; } = new List<CartProduct>();

    }


}
