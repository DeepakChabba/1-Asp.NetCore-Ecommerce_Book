using Ecom_Book.Data;
using Ecom_Book.Models;
using Ecom_Book.Services.CategoryServices;
using Ecom_Book.Services.ProductServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.Internal;

namespace Ecom_Book.Controllers
{
    [Authorize(Roles ="ADMIN")]
    public class ProductController : Controller
    {
        
        private readonly IProductservice _productService;
        private readonly ICategoryservice _categoryservice;
        public ProductController(IProductservice productService, ICategoryservice categoryservice)
        {
           
            _productService = productService;
            _categoryservice = categoryservice;

        }
        
        public IActionResult ProductIndex()
        {
            var productListInDb = _productService.GetAllProducts();
            return View(productListInDb);
        }

        public IActionResult ProductUpsert(int? id)
        {
            Product product = new Product()
            {
                CategoryList = _categoryservice.GetAllCategories().Select(c => new SelectListItem
                {
                    Text = c.CategoryName,
                    Value = c.Id.ToString()
                })
            };
            if (id == null) return View(product);
            var productInDb = _productService.FindProduct(id.GetValueOrDefault()); // Use id.getValueOrDefalut  to convert null to zero  
            if(productInDb==null) return NotFound();
            productInDb.CategoryList = product.CategoryList;

            return View(productInDb); // Pass the product object to the view  
        }
        [HttpPost]
        public async Task<IActionResult> ProductUpsert(Product product, IFormFile imageFile)
        {
            if (ModelState.IsValid)
            {
                // code for image name with extention name set
                if (imageFile != null && imageFile.Length > 0)
                {
                    string wwwRootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/products");
                    Directory.CreateDirectory(wwwRootPath); // Ensure folder exists

                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                    string filePath = Path.Combine(wwwRootPath, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(stream);
                    }

                    // Save relative path in product object
                    product.ImageUrl = "/images/products/" + fileName;
                }
            
                if (product.ProductId == 0)
                {
                    _productService.AddProduct(product);
                }
                else
                {
                    var productInDb = _productService.FindProduct(product.ProductId);
                    if (productInDb == null) return NotFound();
                    productInDb.Title = product.Title;
                    productInDb.Author = product.Author;
                    productInDb.Language = product.Language;
                    productInDb.ListPrice = product.ListPrice;
                    productInDb.Price = product.Price;
                    productInDb.CategoryId = product.CategoryId;
                    productInDb.ImageUrl = product.ImageUrl;

                    _productService.UpdateProduct(productInDb);

                }
                _productService.SaveProduct();
                return RedirectToAction("ProductIndex");
            }
            return View(product);
        }

        public IActionResult ProductDelete(int id)
        {
            var  productInDb = _productService.FindProduct(id);
            if (productInDb == null) return NotFound();
            _productService.RemoveProduct(productInDb);
            _productService.SaveProduct();
            return RedirectToAction("ProductIndex");
        }
    }
}
