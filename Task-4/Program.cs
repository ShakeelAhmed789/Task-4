using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Task_4
{
    class Program
    {
        static async Task Main(string[] args)
        {
            List<Product> products = new List<Product>()
            {
                new Product() { id = 1, name = "Books", price = 34.87, stock = 89 },
                new Product() { id = 2, name = "Laptop", price = 999.99, stock = 70 },
                new Product() { id = 3, name = "Smartphone", price = 499.99, stock = 43 },
                new Product() { id = 4, name = "Headphones", price = 199.99, stock = 3 },
                new Product() { id = 5, name = "Earphones", price = 70.0, stock = 2 }
            };

            int counter = products.Count;

            int choice = 0;
            bool loopTerminator = false;

            Console.WriteLine("************ Welcome to the Pro Inventory System ************\n");

            Console.WriteLine("1. Press 1 to add a new product.");
            Console.WriteLine("2. Press 2 to remove a product.");
            Console.WriteLine("3. Press 3 to update a product by name.");
            Console.WriteLine("4. Press 4 to display all products.");
            Console.WriteLine("5. Press 5 to display products with stock less than 5.");
            Console.WriteLine("6. Press 6 to search a product by name.");
            Console.WriteLine("7. Press 7 to calculate the total value of the inventory.");
            Console.WriteLine("8. Press 8 to save inventory.");
            Console.WriteLine("9. Press 9 to exit.\n");

            while (!loopTerminator)
            {
                Console.Write("****************************************************\n" +
                                  "Please select an option from the menu above: ");

                choice = GetInput();

                switch (choice)
                {
                    case 1:
                        {
                            AddProduct(products, ++counter);
                            break;
                        }

                    case 2:
                        {
                            Console.Write("Provide the ID of the product you want to delete: ");
                            int removeID = GetInput();
                            RemoveProduct(products, removeID);
                            break;
                        }

                    case 3:
                        {
                            Console.Write("Provide the ID of the product you want to update: ");
                            int updateID = GetInput();
                            UpdateProduct(products, updateID);
                            break;
                        }

                    case 4:
                        {
                            DisplayProducts(products);
                            break;
                        }

                    case 5:
                        {
                            StockLessThan5(products);
                            break;
                        }

                    case 6:
                        {
                            Console.Write("Enter the name of the product you want to search: ");
                            string name = Console.ReadLine();
                            SearchProductByName(products, name);
                            break;
                        }

                    case 7:
                        {
                            TotalValueOfInventory(products);
                            break;
                        }

                    case 8:
                        {
                            await SaveInventoryAsync();
                            break;
                        }

                    case 9:
                        {
                            Console.WriteLine("\nExiting the app. Goodbye!");
                            loopTerminator = true;
                            break;
                        }

                    default:
                        {
                            Console.WriteLine("\nInvalid input! Enter the correct input.\n");
                            break;
                        }
                }
            }

            static int GetInput()
            {
                int inputNumber;

                while ((!int.TryParse(Console.ReadLine(), out inputNumber)) ||
                       (inputNumber < 1 || inputNumber > 9))
                {
                    Console.Write("\nInvalid input! Please select an option from the menu above: ");
                }

                return inputNumber;
            }

            // Async Save Method
            static async Task SaveInventoryAsync()
            {
                Console.WriteLine("\nSaving inventory to cloud database...");

                await Task.Delay(3000);

                Console.WriteLine("Inventory saved successfully!\n");
            }

            // Add Products
            static void AddProduct(List<Product> products, int id)
            {
                Console.Write("Enter product name: ");
                string name = Console.ReadLine();

                Console.Write("Enter product price: ");
                double price = double.Parse(Console.ReadLine());

                Console.Write("Enter product stock: ");
                int stock = int.Parse(Console.ReadLine());

                Product newProduct = new Product(id, name, price, stock);

                products.Add(newProduct);

                Console.WriteLine("\nProduct added successfully!\n");
            }

            // Delete Products
            static void RemoveProduct(List<Product> products, int id)
            {
                Product productToRemove = products.FirstOrDefault(p => p.id == id);

                if (productToRemove == null)
                {
                    Console.WriteLine("\nProduct with the specified ID not found.\n");
                }
                else
                {
                    products.Remove(productToRemove);
                    Console.WriteLine("\nProduct removed successfully!\n");
                }
            }

            // Update Products
            static void UpdateProduct(List<Product> products, int id)
            {
                Product updateProduct = products.FirstOrDefault(p => p.id == id);

                if (updateProduct == null)
                {
                    Console.WriteLine("\nProduct with the specified ID not found.\n");
                }
                else
                {
                    Console.Write("Enter the new name: ");
                    string newName = Console.ReadLine();

                    updateProduct.name = newName;

                    Console.WriteLine("\nProduct updated successfully!\n");
                }
            }

            // Display Products
            static void DisplayProducts(List<Product> products)
            {
                Console.WriteLine($"\n{"ID",-5} {"Name",-15} {"Price",-10} {"Stock",-10}");

                foreach (var product in products)
                {
                    Console.WriteLine($"{product.id,-5} {product.name,-15} {product.price,-10} {product.stock,-10}");
                }

                Console.WriteLine();
            }

            // Display products with stock less than 5
            static void StockLessThan5(List<Product> products)
            {
                var filteredProducts = products.Where(p => p.stock < 5);

                Console.WriteLine("\n****************************************************");
                Console.WriteLine("List of products with stock less than 5:\n");

                Console.WriteLine($"{"ID",-5} {"Name",-15} {"Price",-10} {"Stock",-10}");

                foreach (var product in filteredProducts)
                {
                    Console.WriteLine($"{product.id,-5} {product.name,-15} {product.price,-10} {product.stock,-10}");
                }

                Console.WriteLine();
            }

            // Search Product by name
            static void SearchProductByName(List<Product> products, string name)
            {
                var productByName = products.FirstOrDefault(p => p.name == name);

                Console.WriteLine("\n****************************************************");

                if (productByName == null)
                {
                    Console.WriteLine("Product not found.\n");
                    return;
                }

                Console.WriteLine($"{"ID",-5} {"Name",-15} {"Price",-15} {"Stock",-10}");

                Console.WriteLine($"{productByName.id,-5} {productByName.name,-15} " +
                                  $"{productByName.price,-15} {productByName.stock,-10}");

                Console.WriteLine();
            }

            // Total inventory value
            static void TotalValueOfInventory(List<Product> products)
            {
                double totalValue = products.Sum(p => p.price * p.stock);

                Console.WriteLine("\n****************************************************");
                Console.WriteLine($"{"Inventory Total Value:",-25} {totalValue}");
                Console.WriteLine();
            }
        }
    }
}



/*

 async and await are used to run long tasks without freezing the application.

async marks a method as asynchronous.
await waits for the task to finish without blocking the UI thread.

Without async/await, a 10-second save operation in a UI app would freeze the interface, making the app unresponsive until the operation completes.

 */
