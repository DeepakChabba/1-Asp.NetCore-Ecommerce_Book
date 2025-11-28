using Ecom_Book.Data;
using Ecom_Book.Models.Authentication;
using Ecom_Book.Services.AuthenticationService;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Internal;

namespace Ecom_Book.Controllers.Authentication
{
    public class RegisterController : Controller
    {
        //private readonly ApplicationDbContext _context;
        //public RegisterController(ApplicationDbContext context)
        //{
        //    _context = context;
        //}
        private readonly IRegisterService _registerService;
        public RegisterController(IRegisterService registerService)
        {
            _registerService = registerService;
        }

        public IActionResult RegisterIndex()
        {
            Register register = new Register();
            return View(register);
        }
        [HttpPost]
        public IActionResult RegisterIndex(Register register) 
        {
            if (ModelState.IsValid) 
            {
                if (register == null) return NotFound();
                User user = new User();
                user.FirstName = register.FirstName;
                user.LastName = register.LastName;
                user.Email = register.EmailId;
                user.PhoneNumber = register.PhoneNumber;
                user.Gender = register.Gender;
                var salt = _registerService.GenerateSalt(32);
                user.HashPassword = _registerService.HashPassword(register.Password, salt);
                user.SaltKey = salt;
                user.RoleId = 2;
                user.IsActive = true;
                _registerService.AddUser(user);
                _registerService.SaveUser();
                return RedirectToAction("ProductIndex", "Product");
            }
            return View(register);
        }
    }
}
