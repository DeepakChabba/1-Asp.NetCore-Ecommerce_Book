using Ecom_Book.Models.Authentication;
using Ecom_Book.Services.AuthenticationService;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Ecom_Book.Controllers.Authentication
{
    public class LoginController : Controller
    {
        private readonly IRegisterService _registerService;
        private readonly IConfiguration _config;
        public LoginController(IRegisterService registerService, IConfiguration config)
        {
            _registerService = registerService;
            _config = config;
        }
        public IActionResult LoginIndex()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                // Redirect to Home/Index if logged in
                return RedirectToAction("HomeIndex", "Home");
            }
            Login login = new Login();
            return View(login);
        }
        private async Task<string> GenerateJwtTokenAsync(string email, string role, string fisrtName, int userId )
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {

                new Claim(JwtRegisteredClaimNames.Sub, email),
                new Claim(ClaimTypes.Role, role),
                new Claim(JwtRegisteredClaimNames.UniqueName,fisrtName),
                new Claim(ClaimTypes.NameIdentifier, userId.ToString()),              //  have  to add this because to get the user id
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };
            

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(Convert.ToDouble(_config["Jwt:ExpireMinutes"])),
                signingCredentials: creds
            );

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

            // Sign in via Cookie middleware
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, claimsPrincipal, new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = token.ValidTo
            });

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        
        [HttpPost]
        public async Task<IActionResult> LoginIndex(Login login)
        {
            if (ModelState.IsValid)
            {
                if (login == null) return NotFound();

                var userInDb = _registerService.findUser(login.EmailId);
                if (userInDb == null)
                {
                    ModelState.AddModelError(string.Empty, "Invalid Email ");
                    return View(login);
                }

                if (!_registerService.VerifyPassword(login.Password, userInDb.HashPassword, userInDb.SaltKey))
                {
                    ModelState.AddModelError(string.Empty, "Password Not Matched");
                    return View(login);
                }

                // ✅ Await async token generation
                
                var token = await GenerateJwtTokenAsync(userInDb.Email, userInDb.Role.RoleName, userInDb.FirstName, userInDb.UserId);

                // ✅ Save JWT token in cookie
                Response.Cookies.Append("JwtToken", token, new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    Expires = DateTime.UtcNow.AddMinutes(Convert.ToDouble(_config["Jwt:ExpireMinutes"])),
                    SameSite = SameSiteMode.Strict
                });

            
                return RedirectToAction("HomeIndex", "Home");
            }
            return View(login);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            // Remove JWT cookie
            if (Request.Cookies["JwtToken"] != null)
            {
                Response.Cookies.Delete("JwtToken");
            }

            // Sign out cookie authentication
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            // Redirect to login page
            return RedirectToAction("LoginIndex", "Login");
        }
    }


}

