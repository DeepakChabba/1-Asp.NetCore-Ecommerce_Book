using Ecom_Book.Data;
using Ecom_Book.Models;
using Ecom_Book.Services.CategoryServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecom_Book.Controllers
{
    [Authorize(Roles ="ADMIN")]
    public class CategoryController : Controller
    {
        
        private readonly ICategoryservice _categoryservice;
        
        public CategoryController(ICategoryservice categoryservice)
        {
            _categoryservice = categoryservice;

        }
        public IActionResult CategoryIndex() 
        {
            var categoryInDb = _categoryservice.GetAllCategories();
            return View(categoryInDb); 
        }

        public IActionResult CategoryUpsert(int? id)
        {
            Category category = new Category();
            if(id==null) return View(category);

           
            var categoryInDb = _categoryservice.FindCategory(id.GetValueOrDefault());
            return View(categoryInDb);
        }
        [HttpPost]
        public IActionResult CategoryUpsert(Category category)
        {
            if (ModelState.IsValid)
            {
                if (category == null) return NotFound();
                if (category.Id == 0)
                {
                    _categoryservice.AddCategory(category);
                    // _context.Categories.Add(category);
                }
                else
                {
                    var categoryInDb = _categoryservice.FindCategory(category.Id);
                    categoryInDb.CategoryName = category.CategoryName;
                }
                _categoryservice.SaveCategory();
                return RedirectToAction("CategoryIndex");
            }
            return View(category);
            
        }
        public IActionResult CategoryDelete(int id) 
        {
            var categoryInDb = _categoryservice.FindCategory(id);
            if(categoryInDb == null) return NotFound();
            _categoryservice.RemoveCategory(categoryInDb);
            _categoryservice.SaveCategory();
            return RedirectToAction("CategoryIndex");

        }

        
    }
}
