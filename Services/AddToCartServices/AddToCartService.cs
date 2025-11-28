using Ecom_Book.Data;
using Ecom_Book.Models;
using Ecom_Book.Models.AddToCart;
using Ecom_Book.Models.Authentication;
using Microsoft.EntityFrameworkCore;

namespace Ecom_Book.Services.AddToCartServices
{
    public class AddToCartService: IAddToCartService
    {
        private readonly ApplicationDbContext _context;
        public AddToCartService(ApplicationDbContext context)
        {
            _context = context;
        }

        public Product FindProduct(int ProductId)
        {
            return _context.Products.Find(ProductId);
        }

        // find Product In CartProductsTable in productId column not on the primary key
        public CartProduct FindInCartProduct(int id)
        {
            return _context.CartProducts.Where(x => x.Product_Id == id).FirstOrDefault();
        }


        //find userin user table through email id
        public User FindInCartProduct(string email) 
        {
            return _context.Users.Where(x => x.Email == email).FirstOrDefault();
        }

        //
        public IEnumerable<CartProduct> ListCartProduct()
        {
            return _context.CartProducts.Include(x=>x.Category).ToList();
        }

        public void AddCartProduct(CartProduct item)
        {
            _context.CartProducts.Add(item);
            _context.SaveChanges();
        }

        public void UpdateCartProduct(CartProduct item)
        {
            _context.CartProducts.Update(item);
            _context.SaveChanges();
        }

        public void SaveCartProduct()
        {
            _context.SaveChanges();
        }



        
    }
}
