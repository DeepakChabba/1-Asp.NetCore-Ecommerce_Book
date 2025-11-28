using Ecom_Book.Data;
using Microsoft.EntityFrameworkCore;
using Ecom_Book.Models;

namespace Ecom_Book.Services.ProductServices
{
    public class Productservice : IProductservice
    {
        private readonly ApplicationDbContext _context;
        public Productservice(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Product> GetAllProducts()
        {
            return _context.Products.Include(x=>x.Category).ToList();
            
        }

        public Product FindProduct(int id)
        {
             
            return _context.Products.Find(id);
            
            
        }

        public void AddProduct(Product product)
        {
            _context.Products.Add(product);
        }

        public void SaveProduct()
        {
            _context.SaveChanges();
        }


        public void UpdateProduct(Product product)
        {
            _context.Update(product);
            
        }
        public void RemoveProduct(Product product)
        {
            _context.Products.Remove(product);
        }
    }
}
