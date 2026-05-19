using System;
using System.Collections.Generic;
using System.Linq;
using InventoryApp.Models;

namespace InventoryApp.Services
{
    public class InventoryService
    {
        private List<Product> products = new List<Product>();

        public void AddProduct(Product product)
        {
            products.Add(product);
        }

        public void ViewProducts()
        {
            if (products.Count == 0)
            {
                Console.WriteLine("No products available.");
                return;
            }

            foreach (var p in products)
            {
                Console.WriteLine(p);
            }
        }

        public Product GetProductById(int id)
        {
            return products.FirstOrDefault(p => p.Id == id);
        }

        public void ReduceStock(Product product, int quantity)
        {
            if (product.Stock < quantity)
                throw new Exception("Insufficient stock!");

            product.Stock -= quantity;
        }
    }
}