using System;

namespace WpfApp.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        public string? Name { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public int CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public DateTime ExpirationDate { get; set; }

        public int DaysToExpiration => (ExpirationDate - DateTime.Today).Days;
        public bool IsExpiringSoon => DaysToExpiration <= 7;
    }
}
