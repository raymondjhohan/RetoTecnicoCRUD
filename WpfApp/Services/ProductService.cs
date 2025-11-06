using System.Collections.Generic;
using WpfApp.Data;
using WpfApp.Models;

namespace WpfApp.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repo;
        public ProductService(IProductRepository repo)
        {
            _repo = repo;
        }

        public IEnumerable<Category> GetCategories() => _repo.GetCategories();
        public IEnumerable<Product> GetProducts() => _repo.GetProducts();
        public int CreateProduct(Product p) => _repo.InsertProduct(p);
        public void UpdateProduct(Product p) => _repo.UpdateProduct(p);
        public void DeleteProduct(int productId) => _repo.DeleteProduct(productId);
        public IEnumerable<Product> SearchProducts(string name) => _repo.SearchProducts(name);
    }
}
