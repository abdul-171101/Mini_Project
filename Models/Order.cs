using System;
using System.Collections.Generic;
using System.Linq;

namespace InventoryApp.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public List<OrderItem> Items { get; set; } = new List<OrderItem>();

        public double GetTotal()
        {
            return Items.Sum(i => i.Product.Price * i.Quantity);
        }

        public void Display()
        {
            Console.WriteLine($"Order ID: {OrderId}");
            foreach (var item in Items)
            {
                Console.WriteLine($"Product: {item.Product.Name}, Quantity: {item.Quantity}");
            }
            Console.WriteLine($"Total: {GetTotal()}");
        }
    }
}