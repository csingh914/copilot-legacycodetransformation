using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.Http;
using CatalogService.Api.Models;

namespace CatalogService.Api.Controllers
{
    public class ProductsController : ApiController
    {
        private readonly string _connectionString;

        public ProductsController()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["CatalogDb"].ConnectionString;
        }

        // GET api/products
        public IHttpActionResult Get()
        {
            var products = new List<Product>();

            using (var connection = new SqlConnection(_connectionString))
            {
                var command = new SqlCommand("SELECT Id, Name, Price, Stock FROM Products", connection);
                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        products.Add(new Product
                        {
                            Id = (int)reader["Id"],
                            Name = (string)reader["Name"],
                            Price = (decimal)reader["Price"],
                            Stock = (int)reader["Stock"]
                        });
                    }
                }
            }

            return Ok(products);
        }

        // GET api/products/5
        public IHttpActionResult Get(int id)
        {
            Product product = null;

            using (var connection = new SqlConnection(_connectionString))
            {
                var command = new SqlCommand("SELECT Id, Name, Price, Stock FROM Products WHERE Id = @Id", connection);
                command.Parameters.AddWithValue("@Id", id);
                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        product = new Product
                        {
                            Id = (int)reader["Id"],
                            Name = (string)reader["Name"],
                            Price = (decimal)reader["Price"],
                            Stock = (int)reader["Stock"]
                        };
                    }
                }
            }

            if (product == null)
            {
                return NotFound();
            }

            return Ok(product);
        }

        // POST api/products
        public IHttpActionResult Post([FromBody] Product product)
        {
            if (product == null)
                return BadRequest("Product cannot be null");

            using (var connection = new SqlConnection(_connectionString))
            {
                var command = new SqlCommand("INSERT INTO Products (Name, Price, Stock) VALUES (@Name, @Price, @Stock); SELECT SCOPE_IDENTITY();", connection);
                command.Parameters.AddWithValue("@Name", product.Name);
                command.Parameters.AddWithValue("@Price", product.Price);
                command.Parameters.AddWithValue("@Stock", product.Stock);
                
                connection.Open();
                var id = Convert.ToInt32(command.ExecuteScalar());
                product.Id = id;
            }

            return CreatedAtRoute("DefaultApi", new { id = product.Id }, product);
        }
    }
}