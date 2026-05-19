using System;
using System.Collections.Generic;
using InventoryApp.Models;
using InventoryApp.Services;

namespace InventoryApp
{
    class Program
    {
        static void Main(string[] args)
        {
            InventoryService inventory = new InventoryService();
            OrderService orderService = new OrderService();

            while (true)
            {
                Console.WriteLine("\n--- Inventory System ---");
                Console.WriteLine("1. Add Product");
                Console.WriteLine("2. View Products");
                Console.WriteLine("3. Place Order");
                Console.WriteLine("4. Exit");

                Console.Write("Choose option: ");
                int choice;

                try
                {
                    choice = int.Parse(Console.ReadLine());
                }
                catch
                {
                    Console.WriteLine("Invalid input!");
                    continue;
                }

                try
                {
                    switch (choice)
                    {
                        case 1:
                            Console.Write("Enter ID: ");
                            int id = int.Parse(Console.ReadLine());

                            Console.Write("Enter Name: ");
                            string name = Console.ReadLine();

                            Console.Write("Enter Price: ");
                            double price = double.Parse(Console.ReadLine());

                            Console.Write("Enter Stock: ");
                            int stock = int.Parse(Console.ReadLine());

                            inventory.AddProduct(new Product
                            {
                                Id = id,
                                Name = name,
                                Price = price,
                                Stock = stock
                            });

                            Console.WriteLine("Product added successfully!");
                            break;

                        case 2:
                            inventory.ViewProducts();
                            break;

                        case 3:
                            var orderItems = new List<(Product product, int quantity)>();

                            while (true)
                            {
                                Console.Write("Enter Product ID (or 0 to finish): ");
                                int pid = int.Parse(Console.ReadLine());

                                if (pid == 0)
                                    break;

                                var product = inventory.GetProductById(pid);

                                if (product == null)
                                {
                                    Console.WriteLine("Product not found!");
                                    continue;
                                }

                                Console.Write("Enter Quantity: ");
                                int qty = int.Parse(Console.ReadLine());

                                orderItems.Add((product, qty));
                            }

                            var order = orderService.PlaceOrder(orderItems, inventory);
                            Console.WriteLine("Order placed successfully!");
                            order.Display();
                            break;

                        case 4:
                            return;

                        default:
                            Console.WriteLine("Invalid choice!");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }
    }
}