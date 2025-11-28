using Ecom_Book.Data;
using Ecom_Book.Models.AddToCart;
using Ecom_Book.Models.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Stripe.BillingPortal;
using Stripe.Checkout;
using System.Security.Claims;
using static System.Net.WebRequestMethods;



namespace Ecom_Book.Controllers.Cart_Product
{
    public class CheckOutController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CheckOutController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult CheckOutIndex( decimal grandTotal)
        {
            ViewBag.GrandTotal = grandTotal;
            return View();
        }

        [HttpPost]
        public IActionResult ProcessPayment(decimal amount) {
            var value1 = amount;

            var domain = "https://localhost:44326"; // replace with your site URL

            var options = new Stripe.Checkout.SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                LineItems = new List<SessionLineItemOptions>
            {
                new SessionLineItemOptions
                {
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        UnitAmount = (long)(amount * 100), // Stripe uses cents
                        Currency = "usd",
                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name = "Shopping Cart Payment"
                        },
                    },
                    Quantity = 1,
                },
            },
                Mode = "payment",
                SuccessUrl = "https://localhost:44326/CheckOut/Success?session_id={CHECKOUT_SESSION_ID}",
                CancelUrl = "https://localhost:44326/CheckOut/Cancel",
            };

            var service = new Stripe.Checkout.SessionService();
            Stripe.Checkout.Session session = service.Create(options);

            Response.Headers.Add("Location", session.Url);
            return new StatusCodeResult(303);
        }


        public async Task<IActionResult> Success(string session_id)
        {
            var getUserEmailfromClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(getUserEmailfromClaim))
                return Unauthorized("User ID not found in token.");

            //from userId in Claim Comes
            int userId = int.Parse(getUserEmailfromClaim);

            //from email in claim Comes
            //string userEmailId = getUserEmailfromClaim;
            //var getUserEmailFromUsers = _context.Users.FirstOrDefault(u => u.Email == userEmailId);
            //var userId = getUserEmailFromUsers.UserId;

            // 2 Retrieve the Stripe checkout session using the session_id
            var sessionService = new Stripe.Checkout.SessionService();
            var stripeSession = sessionService.Get(session_id);  

            // get cart from id
            var userCart = await _context.Carts.Include(ci => ci.cartItem).ThenInclude(p => p.Product).ThenInclude(c => c.Category).FirstOrDefaultAsync(u => u.User_Id == userId);

            if (userCart == null)
                return NotFound("No cart found for this user.");


            // create Order
            var order = new Models.CartOrder.Order
            {
                Order_Date = DateTime.UtcNow,
                UserId = userId,
                Order_PaymentStatus = stripeSession.PaymentStatus,
                Order_paymentReferance= session_id,
                Order_Amount = (decimal)(stripeSession.AmountTotal / 100.0m),
                Items = userCart.cartItem.Select(ci => new Models.CartOrder.OrderItem
                {
                    ProductId = ci.Product_Id,
                    OrderItem_Name = ci.CartProduct_Title,
                    OrderItem_Quantity = ci.CartProduct_Quantity,
                    Order_Price = (int)ci.CartProduct_Price         // cartproduct price in decimal toint convert
                }).ToList()

            };
            _context.Orders.Add(order);

            if (userCart != null && userCart.cartItem != null && userCart.cartItem.Any())
            {
                _context.CartProducts.RemoveRange(userCart.cartItem);   // remove all the items from cart
                await _context.SaveChangesAsync();
            }
            return View();
        }



    }
}
