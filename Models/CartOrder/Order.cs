using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ecom_Book.Models.CartOrder
{
    public class Order
    {
        [Key]
        public int Order_Id { get; set; }
        public DateTime Order_Date { get; set; } = DateTime.UtcNow;
        public int UserId { get; set; }
        public string Order_Number { get; set; }= Guid.NewGuid().ToString();
        public string Order_PaymentStatus { get; set; }
        public string Order_paymentReferance { get; set; }
        public  decimal Order_Amount { get; set; }
        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();

    }

    public class OrderItem
    {

        [Key]
        public int OrderItem_Id { get; set; }
        public int ProductId { get; set; }
        [ForeignKey("ProductId")]

        public string OrderItem_Name { get; set; }
        public Product Product { get; set; }

        public int OrderItem_Quantity { get; set; }
        public int Order_Price { get; set; }
        public int Order_Id { get; set; }
        
        [ForeignKey("Order_Id")]
        public Order Order { get; set; }

    }

}