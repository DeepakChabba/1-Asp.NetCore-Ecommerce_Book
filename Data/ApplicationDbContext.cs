using Ecom_Book.Models;
using Ecom_Book.Models.AddToCart;
using Ecom_Book.Models.Authentication;
using Ecom_Book.Models.CartOrder;
using Microsoft.EntityFrameworkCore;

namespace Ecom_Book.Data
{
    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext>options) : base(options)
        {
        }
        public DbSet<Category>Categories  { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<CartProduct> CartProducts { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

    }
}
