using Ecom_Book.Data;
using Ecom_Book.Models.AddToCart;
using Ecom_Book.Models.Authentication;
using Ecom_Book.Services.AddToCartServices;
using Ecom_Book.Services.AuthenticationService;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Net;
using System.Security.Claims;

namespace Ecom_Book.Controllers.Cart_Product
{
    public class AddToCartController : Controller
    {
        private readonly IAddToCartService _addToCartService;
        private readonly IRegisterService _registerService;
        private readonly ApplicationDbContext _context;
        public AddToCartController(IAddToCartService addToCartService,IRegisterService registerService, ApplicationDbContext context)
        {
            _addToCartService = addToCartService;
            _registerService = registerService;
            _context = context;
        }
        public IActionResult AddToCartIndex()
        {
            var getUserEmailfromClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            if (string.IsNullOrEmpty(getUserEmailfromClaim))
                return Unauthorized("User ID not found in token.");
            string userEmailId = getUserEmailfromClaim;

            //from email in claim 
            
            var getUserEmailFromUsers = _context.Users.FirstOrDefault(u => u.Email == userEmailId);
            var userId = getUserEmailFromUsers.UserId;
            //var userIdFromCart1 = _context.Carts.Where(c => c.User_Id == userId).Select(c => c.User_Id).FirstOrDefault();
            //var carts1 = _context.Carts.Include(i => i.cartItem).ThenInclude(i => i.Product).ThenInclude(cat => cat.Category).FirstOrDefault(c => c.User_Id == userIdFromCart.User_Id);

            var userIdFromCart = _context.Carts.FirstOrDefault(c => c.User_Id == userId);
            
            if (userIdFromCart == null )
            {
                return View(new List<Cart>());
            }
            else
            {
                var carts = _context.Carts.Include(i => i.cartItem).ThenInclude(i => i.Product).ThenInclude(cat => cat.Category).Where(c => c.User_Id == userIdFromCart.User_Id).ToList();
                return View(carts);
            }

        }

        public async Task<IActionResult> AddToCartItem(int id)
        {

            var book = _addToCartService.FindProduct(id);
            if (book == null) { return NotFound(); }

            var userEmailInClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userEmailInClaim))
                    return Unauthorized("User not found, Login First.");
            
            //from email in claim 
            string userEmail = userEmailInClaim;
            var getUserId_fromCartproduct = _context.Users.Where(u => u.Email == userEmail).FirstOrDefault();
            var userId = getUserId_fromCartproduct.UserId;
            //var getUserId_fromCartproduct = _addToCartService.FindInCartProduct(userEmail);
            //var userId = getUserId_fromCartproduct.UserId;

             //for int id
            // int userId = int.Parse(userEmailInClaim);

            var cart =  _context.Carts.Include(c=> c.cartItem).FirstOrDefault(c => c.User_Id == userId);

            if(cart == null)
            {
                cart = new Cart { User_Id = userId };
                _context.Carts.Add(cart);
                _context.SaveChanges();
            }
            var existItemInCart= cart.cartItem.FirstOrDefault(i => i.Product_Id == book.ProductId);
            if (existItemInCart != null)
            {
                TempData["cartMessage"] = "Product is already in the cart.";
            }
            else 
            {
                cart.cartItem.Add(new CartProduct
                {
                    CartProduct_Title = book.Title,
                    Product_Id = book.ProductId,
                    CartProduct_Language = book.Language,
                    CartProduct_ImageUrl = book.ImageUrl,
                    CartProduct_Quantity = 1,
                    CartProduct_Price = book.Price,
                    CategoryId = book.CategoryId,
                });

            }
            _context.SaveChanges();
            return RedirectToAction("HomeIndex", "Home");
            
        }

        // change the quantity of CartItems Products
        [HttpPost]
        public IActionResult UpdateQuantity(int bookId, int bookQty,  int cartId)
        {
            if (bookQty != null && bookQty != null && cartId != null )
            {              
                var productInCartDb = _context.CartProducts.FirstOrDefault(u=> u.CartId == cartId && u.Product_Id == bookId);
  
                productInCartDb.CartProduct_Quantity = bookQty;
                _addToCartService.UpdateCartProduct(productInCartDb);
                //_addToCartService.SaveCartProduct();
                return RedirectToAction("AddToCartIndex");
            }

            return RedirectToAction("AddToCartIndex");
        }

        // Remove the Cart items

        [HttpGet]
        public async Task<IActionResult> DeleteCartItem(int id) 
            {
            if (id == 0) return NotFound();
            
            // for remove the cart from Carttable if no ProductItemFind;
            
            var getUserEmailFromClaims = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(getUserEmailFromClaims))
                return Unauthorized("User ID not found in token.");
            var getUserId = _context.Users.FirstOrDefault(u => u.Email == getUserEmailFromClaims).UserId;

            //get cartid using userID from Carts table
            var getCartIdfromCarts = _context.Carts.Include(c=>c.cartItem).FirstOrDefault(x=>x.User_Id==getUserId);



            var getCartIdFromCattProduct = getCartIdfromCarts.cartItem.FirstOrDefault(x => x.Product_Id == id);
            _context.Remove(getCartIdFromCattProduct);
            await _context.SaveChangesAsync();

            // remove cart from carts table when there is no product in the cartProduct table

            var countCartItem = _context.Carts.Include(c => c.cartItem).FirstOrDefault(x => x.User_Id == getUserId);
             if(countCartItem.cartItem.Count == 0) 
             {

                var getCart = await _context.Carts.FindAsync(getCartIdfromCarts.Id);
                _context.Carts.Remove(getCart);
                 await _context.SaveChangesAsync();

             }

            return RedirectToAction("AddToCartIndex");
        }



    }
}
