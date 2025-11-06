using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using WpfApp.Models;

namespace WpfApp.Data
{
    public class SqlProductRepository : IProductRepository
    {
        // CHANGE connection string as needed.
        private readonly string _connectionString = "Server=.;Database=WpfMedDb;Trusted_Connection=True;";

        public IEnumerable<Category> GetCategories()
        {
            var list = new List<Category>();
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_GetCategories", conn) { CommandType = CommandType.StoredProcedure };
            conn.Open();
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                list.Add(new Category { CategoryId = (int)rdr["CategoryId"], Name = rdr["Name"].ToString() });
            }
            return list;
        }

        public IEnumerable<Product> GetProducts()
        {
            var list = new List<Product>();
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_GetProducts", conn) { CommandType = CommandType.StoredProcedure };
            conn.Open();
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                list.Add(Map(rdr));
            }
            return list;
        }

        public int InsertProduct(Product p)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_InsertProduct", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@Name", p.Name ?? string.Empty);
            cmd.Parameters.AddWithValue("@Price", p.Price);
            cmd.Parameters.AddWithValue("@Stock", p.Stock);
            cmd.Parameters.AddWithValue("@CategoryId", p.CategoryId);
            cmd.Parameters.AddWithValue("@ExpirationDate", p.ExpirationDate.Date);
            conn.Open();
            var res = cmd.ExecuteScalar();
            return Convert.ToInt32(res);
        }

        public void UpdateProduct(Product p)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_UpdateProduct", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@ProductId", p.ProductId);
            cmd.Parameters.AddWithValue("@Name", p.Name ?? string.Empty);
            cmd.Parameters.AddWithValue("@Price", p.Price);
            cmd.Parameters.AddWithValue("@Stock", p.Stock);
            cmd.Parameters.AddWithValue("@CategoryId", p.CategoryId);
            cmd.Parameters.AddWithValue("@ExpirationDate", p.ExpirationDate.Date);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void DeleteProduct(int productId)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_DeleteProduct", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@ProductId", productId);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public IEnumerable<Product> SearchProducts(string name)
        {
            var list = new List<Product>();
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_SearchProducts", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@Name", name ?? string.Empty);
            conn.Open();
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                list.Add(Map(rdr));
            }
            return list;
        }

        private Product Map(SqlDataReader rdr) => new Product
        {
            ProductId = (int)rdr["ProductId"],
            Name = rdr["Name"].ToString(),
            Price = (decimal)rdr["Price"],
            Stock = (int)rdr["Stock"],
            CategoryId = (int)rdr["CategoryId"],
            CategoryName = rdr["CategoryName"].ToString(),
            ExpirationDate = (DateTime)rdr["ExpirationDate"]
        };
    }
}
