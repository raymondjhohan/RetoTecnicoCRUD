using System.Collections.Generic;
using WpfApp.Models;

namespace WpfApp.Services
{
    public interface IProductService
    {
        IEnumerable<Category> GetCategories();
        IEnumerable<Product> GetProducts();
        int CreateProduct(Product p);
        void UpdateProduct(Product p);
        void DeleteProduct(int productId);
        IEnumerable<Product> SearchProducts(string name);
    }
}
