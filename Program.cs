

using System.Runtime.InteropServices;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Quantity { get; set; }
}


public class Program
{
    public static List<Product> _lstProducts = new List<Product>();
    public static Dictionary<int, Product> _dictProduct = new Dictionary<int, Product>();

    // Safe sample data creation
    public static List<Product> SampleProducts()
    {
        try
        {
            _lstProducts = new List<Product>
            {
                new Product { Id = 1, Name = "Laptop", Price = 999.99m, Quantity = 10 },
                new Product { Id = 2, Name = "Smartphone", Price = 499.99m, Quantity = 25 },
                new Product { Id = 3, Name = "Tablet", Price = 299.99m, Quantity = 15 },
                new Product { Id = 4, Name = "Headphones", Price = 89.99m, Quantity = 50 },
                new Product { Id = 5, Name = "Smartwatch", Price = 199.99m, Quantity = 30 }
            };
            GetDataFromSample();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error creating sample products: {ex.Message}");
            _lstProducts = new List<Product>();
            _dictProduct = new Dictionary<int, Product>();
        }
        return _lstProducts;
    }

    public static Dictionary<int, Product> GetDataFromSample()
    {
        try
        {
            // ToDictionary can throw on duplicate keys; handle duplicates by first grouping by Id and taking the first entry
            _dictProduct = _lstProducts
                .GroupBy(p => p.Id)
                .ToDictionary(g => g.Key, g => g.First());
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error building product dictionary: {ex.Message}");
            _dictProduct = new Dictionary<int, Product>();
            foreach (var p in _lstProducts ?? Enumerable.Empty<Product>())
            {
                if (!_dictProduct.ContainsKey(p.Id))
                {
                    _dictProduct[p.Id] = p;
                }
            }
        }
        return _dictProduct;
    }

    // Robust input helpers
    private static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Input cannot be empty. Please enter a valid integer.");
                continue;
            }
            if (int.TryParse(input.Trim(), out int value))
            {
                return value;
            }
            Console.WriteLine("Invalid integer. Please try again.");
        }
    }

    private static decimal ReadDecimal(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Input cannot be empty. Please enter a valid decimal number.");
                continue;
            }
            if (decimal.TryParse(input.Trim(), out decimal value))
            {
                return value;
            }
            Console.WriteLine("Invalid decimal number. Please try again (use '.' or ',' depending on culture).");
        }
    }

    private static string ReadString(string prompt, bool required = true)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (input is null) input = string.Empty;
            if (required && string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Input cannot be empty. Please enter a valid value.");
                continue;
            }
            return input.Trim();
        }
    }

    public void AddProduct()
    {
        try
        {
            int id = ReadInt("Enter the id: ");
            if (_dictProduct.ContainsKey(id))
            {
                Console.WriteLine("Key already exists. Please choose another Id.");
                return;
            }

            string name = ReadString("Enter the name: ");
            decimal price = ReadDecimal("Enter the price: ");
            if (price < 0)
            {
                Console.WriteLine("Price cannot be negative.");
                return;
            }
            int quantity = ReadInt("Enter the quantity: ");
            if (quantity < 0)
            {
                Console.WriteLine("Quantity cannot be negative.");
                return;
            }

            var newProduct = new Product { Id = id, Name = name, Price = price, Quantity = quantity };

            // Ensure atomicity: add to list then to dictionary; rollback dictionary add on failure
            _lstProducts.Add(newProduct);
            try
            {
                _dictProduct.Add(newProduct.Id, newProduct);
            }
            catch (Exception ex)
            {
                // Rollback list addition if dictionary add fails for any reason
                _lstProducts.Remove(newProduct);
                Console.WriteLine($"Failed to register product in dictionary: {ex.Message}");
                return;
            }

            Console.WriteLine("Product added successfully.");
            ShowProduct();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An unexpected error occurred while adding product: {ex.Message}");
        }
    }

    public void ShowProduct()
    {
        try
        {
            var products = _lstProducts ?? new List<Product>();
            if (!products.Any())
            {
                Console.WriteLine("No products available.");
                return;
            }

            Console.WriteLine("Product List:");
            Console.WriteLine($"{"Id",-8} {"Name",-18} {"Price",-10} {"Quantity",-10}");
            foreach (var product in products)
            {
                // Guard against null product fields
                string name = product?.Name ?? "<null>";
                decimal price = product?.Price ?? 0m;
                int qty = product?.Quantity ?? 0;
                int pid = product?.Id ?? 0;
                Console.WriteLine($"{pid,-8} {name,-18}{price,-10}{qty,-10}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error displaying products: {ex.Message}");
        }
    }

    public void ProductById(int Id)
    {
        try
        {
            if (_dictProduct == null)
            {
                Console.WriteLine("Product data not initialized.");
                return;
            }

            if (_dictProduct.TryGetValue(Id, out Product? prod) && prod is not null)
            {
                Console.WriteLine($"Product found: Id={prod.Id}, Name={prod.Name}, Price={prod.Price}, Quantity={prod.Quantity}");
            }
            else
            {
                Console.WriteLine("Product not found.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error finding product: {ex.Message}");
        }
    }

    public void RmoveProduct(int Id)
    {
        try
        {
            if (_dictProduct == null)
            {
                Console.WriteLine("Product data not initialized.");
                return;
            }

            if (_dictProduct.TryGetValue(Id, out Product? prod) && prod is not null)
            {
                bool removedFromList = _lstProducts.Remove(prod);
                bool removedFromDict = _dictProduct.Remove(Id);
                if (removedFromList && removedFromDict)
                {
                    Console.WriteLine("Product removed successfully.");
                }
                else if (removedFromDict)
                {
                    Console.WriteLine("Product removed from dictionary but not found/removed from list.");
                }
                else
                {
                    Console.WriteLine("Failed to remove product.");
                }
            }
            else
            {
                Console.WriteLine("Product not found.");
            }
            ShowProduct();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error removing product: {ex.Message}");
        }
    }

    private static void Main(string[] args)
    {
        Program program = new Program();
        SampleProducts();

        while (true)
        {
            try
            {
                Console.WriteLine();
                Console.WriteLine("Press 1 to Show Products, 2 to add product, 3 to find Product by id, 4 to remove Product by id, 5 to Exit:");
                string? input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("No input provided. Please enter a number between 1 and 5.");
                    continue;
                }

                switch (input.Trim())
                {
                    case "1":
                        program.ShowProduct();
                        break;
                    case "2":
                        program.AddProduct();
                        break;
                    case "3":
                        {
                            int id = ReadInt("Enter the id: ");
                            program.ProductById(id);
                            break;
                        }
                    case "4":
                        {
                            int removeId = ReadInt("Enter the id to remove: ");
                            program.RmoveProduct(removeId);
                            break;
                        }
                    case "5":
                        Console.WriteLine("Exiting the program.");
                        return;
                    default:
                        Console.WriteLine("Invalid input. Please try again.");
                        break;
                }
            }
            catch (Exception ex)
            {
                // Catch-all for unexpected errors to keep the app running
                Console.WriteLine($"An unexpected error occurred: {ex.Message}");
            }
        }
    }
}