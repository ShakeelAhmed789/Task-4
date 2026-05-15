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
                new Product(1, "Books", 34.87, 89 ),
                new Product(2, "Laptop", 999.99, 70),
                new Product(3, "Smartphone", 499.99, 43),
                new Product(4, "Headphones", 199.99, 3),
                new Product(5, "Earphones", 70.0, 2)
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

            //Get User Input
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
                Product productToRemove = products.FirstOrDefault(p => p.Id == id);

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
                Product updateProduct = products.FirstOrDefault(p => p.Id == id);

                if (updateProduct == null)
                {
                    Console.WriteLine("\nProduct with the specified ID not found.\n");
                }
                else
                {
                    Console.Write("Enter the new name: ");
                    string newName = Console.ReadLine();

                    updateProduct.Name = newName;

                    Console.WriteLine("\nProduct updated successfully!\n");
                }
            }

            // Display Products
            static void DisplayProducts(List<Product> products)
            {
                Console.WriteLine($"\n{"ID",-5} {"Name",-15} {"Price",-10} {"Stock",-10}");

                foreach (var product in products)
                {
                    Console.WriteLine($"{product.Id,-5} {product.Name,-15} {product.Price,-10} {product.Stock,-10}");
                }

                Console.WriteLine();
            }

            // Display products with stock less than 5
            static void StockLessThan5(List<Product> products)
            {
                var filteredProducts = products.Where(p => p.Stock < 5);

                Console.WriteLine("\n****************************************************");
                Console.WriteLine("List of products with stock less than 5:\n");

                Console.WriteLine($"{"ID",-5} {"Name",-15} {"Price",-10} {"Stock",-10}");

                foreach (var product in filteredProducts)
                {
                    Console.WriteLine($"{product.Id,-5} {product.Name,-15} {product.Price,-10} {product.Stock,-10}");
                }

                Console.WriteLine();
            }

            // Search Product by name
            static void SearchProductByName(List<Product> products, string name)
            {
                var productByName = products.FirstOrDefault(p => p.Name == name);

                Console.WriteLine("\n****************************************************");

                if (productByName == null)
                {
                    Console.WriteLine("Product not found.\n");
                    return;
                }

                Console.WriteLine($"{"ID",-5} {"Name",-15} {"Price",-15} {"Stock",-10}");

                Console.WriteLine($"{productByName.Id,-5} {productByName.Name , -15} " +
                                  $"{productByName.Price,-15} {productByName.Stock,-10}");

                Console.WriteLine();
            }

            // Total inventory value
            static void TotalValueOfInventory(List<Product> products)
            {
                double totalValue = products.Sum(p => p.Price * p.Stock);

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

    Without async/await, a 10-second save operation in a UI app would freeze the interface, 
    making the app unresponsive until the operation completes.

 */
