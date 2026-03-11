using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Program.Models;
using Program.Services;
using Program.Strategies;
using Program.Interfaces;

namespace Program
{
    class Program
    {
        static void Main(string[] args)
        {
            var catalog = CatalogService.Load();

            while (true) 
            {
                Console.Clear();
                Console.WriteLine("=== SISTEM E-COMMERCE (SOLID) ===");
                Console.WriteLine("1. Enter as ADMINISTRATOR");
                Console.WriteLine("2. Enter as CLIENT");
                Console.WriteLine("0. Exit");
                Console.Write("Enter your choice: ");
                string role = Console.ReadLine();

                if (role == "0") break;
                if (role == "1") RunAdminMenu(catalog);
                else if (role == "2") RunClientMenu(catalog);
            }
        }

        static void RunAdminMenu(List<Product> catalog)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("\n--- ADMINISTRATOR ---");
                Console.WriteLine("1. Manage Products");
                Console.WriteLine("2. View Payment Methods");
                Console.WriteLine("3. View Shipping Options");
                Console.WriteLine("0. Back to Main Menu");
                Console.Write("Option: ");
                string opt = Console.ReadLine();

                if (opt == "0") break;

                switch (opt)
                {
                    case "1":
                        ManageProductsFlow(catalog);
                        break;
                    case "2":
                        Console.WriteLine("\nAvailable Payment Methods:");
                        Console.WriteLine("- Credit Card");
                        Console.WriteLine("- Visa Card");
                        Console.WriteLine("- Paypal");
                        Console.WriteLine("\nPress any key to continue...");
                        Console.ReadKey();
                        break;
                    case "3":
                        Console.WriteLine("\nAvailable Shipping Options:");
                        Console.WriteLine("- DHL Express");
                        Console.WriteLine("- FanCourier");
                        Console.WriteLine("- Postman");
                        Console.WriteLine("\nPress any key to continue...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void ManageProductsFlow(List<Product> catalog)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine($"\n---Product MANAGEMENT ---");
                Console.WriteLine("1. Add a new option");
                Console.WriteLine("2. List all options");
                Console.WriteLine("0. Back");
                Console.Write("Option: ");
                string opt = Console.ReadLine();

                if (opt == "0") break;

                if (opt == "1")
                {
                    Console.Write("Product Name: ");
                    string name = Console.ReadLine();
                    Console.Write("Price: ");
                    if (decimal.TryParse(Console.ReadLine(), out decimal price))
                    {
                        int nextId = catalog.Any() ? catalog.Max(p => p.Id) + 1 : 1;
                        catalog.Add(new Product { Id = nextId, Name = name, Price = price });
                        CatalogService.Save(catalog);
                        Console.WriteLine("Product added! Press enter...");
                        Console.ReadKey();
                    }
                }
                else if (opt == "2")
                {
                    Console.WriteLine("\n--- Current Catalog ---");
                    if (!catalog.Any()) Console.WriteLine("Catalog is empty.");
                    else catalog.ForEach(p => Console.WriteLine($"{p.Id}. {p.Name} - ${p.Price}"));
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                }
            }
        }

        static void RunClientMenu(List<Product> catalog)
        {
            var cart = new ShoppingCart();
            Console.Clear();
            Console.WriteLine("\n--- E-Shop Terminal ---");
            foreach (var p in catalog) 
                Console.WriteLine($"{p.Id}. {p.Name} - ${p.Price}");

            while (true)
            {
                Console.Write("\nEnter product ID (0 to finish, v to visualize cart): ");
                string input = Console.ReadLine()?.ToLower();
                if (input == "0") break;

                if (input == "v")
                {   
                    var items = cart.GetItems();
                    Console.WriteLine("\n--- Your cart ---");
                    if (!items.Any()) Console.WriteLine("Your cart is empty.");
                    else 
                    {
                        items.ForEach(i => Console.WriteLine($"- {i.Name}: ${i.Price}"));
                        Console.WriteLine($"Subtotal: ${cart.CalculateTotal()}");
                    }
                    Console.WriteLine("------------------------");
                    continue;
                }

                if (int.TryParse(input, out int id))
                {
                    var selected = catalog.Find(p => p.Id == id);
                    if (selected != null) {
                        cart.AddProduct(selected);
                        Console.WriteLine($"Added: {selected.Name} (Total: ${cart.CalculateTotal()})");
                    }
                    else Console.WriteLine("Did not found!");
                }
            }

            Console.WriteLine("\nChoose the payment method:");
            Console.WriteLine("1. Credit Card");
            Console.WriteLine("2. Visa Card");
            Console.WriteLine("3. Paypal");
            Console.Write("Enter your choice: ");
            string pChoice = Console.ReadLine();
            
            Payment selectedPayment = pChoice switch
            {
                "3" => new Paypal(), "2" => new VisaCard(), "1" => new Card()
            };

            Console.WriteLine("\nChoose the courier:");
            Console.WriteLine("1. DHL Express");
            Console.WriteLine("2. FanCourier");
            Console.WriteLine("3. Postman");
            Console.Write("Enter your choice: ");
            string sChoice = Console.ReadLine();

            Shippment selectedShipping = sChoice switch
            {
                "3" => new Postman(), "2" => new FanCourier(), "1" => new Carrier()
            };

            var order = new Order(cart, selectedPayment, selectedShipping);
            order.Discount = new DiscountProcentage(); 
            order.FinalizeOrder();
            Console.WriteLine("\nThe order has been processed. Press any key...");
            Console.ReadKey();
        }
    }
}
