using Ecom_Book.Data;
using Ecom_Book.Models;

namespace Ecom_Book.Services.CategoryServices
{
    public class Categoryservice : ICategoryservice
    {
        private readonly ApplicationDbContext _context;
        public Categoryservice(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Category> GetAllCategories()
        {
            return _context.Categories.ToList();
        }

        public Category FindCategory(int id)
        {
            var category = _context.Categories.Find(id);
            if (category == null)
            {
                throw new InvalidOperationException($"Category with ID {id} not found.");
            }
            return category;
        }

        public void AddCategory(Category category)
        {
            _context.Categories.Add(category);
            
        }

        public void SaveCategory()
        {
            _context.SaveChanges();
            
        }

        public void RemoveCategory(Category catrgory)
        {
            _context.Categories.Remove(catrgory);
            
        }
    }
}
