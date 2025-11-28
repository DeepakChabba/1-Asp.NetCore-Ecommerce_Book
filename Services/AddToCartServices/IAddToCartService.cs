using Ecom_Book.Models;
using Ecom_Book.Models.AddToCart;
using Ecom_Book.Models.Authentication;

namespace Ecom_Book.Services.AddToCartServices
{
    public interface IAddToCartService
    {
        Product FindProduct(int ProductId);

        void AddCartProduct(CartProduct item);

        void UpdateCartProduct(CartProduct item);
        void SaveCartProduct();
        CartProduct FindInCartProduct(int id);
        User FindInCartProduct(string email);

        IEnumerable<CartProduct> ListCartProduct();

    }
}
