using System.Collections.Generic;
using WpfApp.Models;

namespace WpfApp.Data
{
    public interface IProductRepository
    {
        IEnumerable<Category> GetCategories();
        IEnumerable<Product> GetProducts();
        int InsertProduct(Product p);
        void UpdateProduct(Product p);
        void DeleteProduct(int productId);
        IEnumerable<Product> SearchProducts(string name);
    }
}
