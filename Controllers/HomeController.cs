using System.Diagnostics;
using Ecom_Book.Data;
using Ecom_Book.Models;
using Ecom_Book.Services.ProductServices;
using Microsoft.AspNetCore.Mvc;

namespace Ecom_Book.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;
        private readonly IProductservice _productService;

        public HomeController(ILogger<HomeController> logger, IProductservice productService)
        {
            _logger = logger;
            _productService = productService;

        }

        public IActionResult HomeIndex()
        {
            var productsInDB = _productService.GetAllProducts();
            if(productsInDB== null) return NotFound();
            return View(productsInDB);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
