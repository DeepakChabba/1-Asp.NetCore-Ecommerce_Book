using Ecom_Book.Models;

namespace Ecom_Book.Services.ProductServices
{
    public interface IProductservice
    {
        // get alllist data From DB
        IEnumerable<Product> GetAllProducts();

        //find the product in DB
        Product FindProduct(int id);
        
        //Add the product in DB
        void AddProduct(Product product);

        void UpdateProduct(Product product);

        void SaveProduct();
        void RemoveProduct(Product product);
    }
}
