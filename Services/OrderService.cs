using System;
using System.Collections.Generic;
using InventoryApp.Models;

namespace InventoryApp.Services
{
    public class OrderService
    {
        private int orderCounter = 1;

        public Order PlaceOrder(List<(Product product, int quantity)> items, InventoryService inventory)
        {
            Order order = new Order { OrderId = orderCounter++ };

            foreach (var item in items)
            {
                if (item.product == null)
                    throw new Exception("Product not found!");

                inventory.ReduceStock(item.product, item.quantity);

                order.Items.Add(new OrderItem
                {
                    Product = item.product,
                    Quantity = item.quantity
                });
            }

            return order;
        }
    }
}