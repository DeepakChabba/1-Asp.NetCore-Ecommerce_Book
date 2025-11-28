using Ecom_Book.Models;

namespace Ecom_Book.Services.CategoryServices
{
    public interface ICategoryservice
    {
        IEnumerable<Category> GetAllCategories();
        Category FindCategory(int id);
        void AddCategory(Category category);
        void SaveCategory();
        void RemoveCategory(Category catrgory);
    }
}
