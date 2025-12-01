using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace DataTier
{
    public static class ProductRepository
    {
        public static List<Product> GetAllProducts(string filePath)
        {
            var products = new List<Product>();

            try
            {
                if (!File.Exists(filePath))
                {
                    // Создаем тестовые данные, если файла нет
                    CreateSampleData(filePath);
                }

                var lines = File.ReadAllLines(filePath);
                foreach (var line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    var parts = line.Split('/').Select(p => p.Trim()).ToArray();
                    if (parts.Length >= 4)
                    {
                        var product = new Product
                        {
                            Name = parts[0],
                            Price = decimal.Parse(parts[1]),
                            Quantity = int.Parse(parts[2]),
                            Store = parts[3]
                        };
                        products.Add(product);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error reading file: {ex.Message}");
            }

            return products;
        }

        public static void SaveAllProducts(List<Product> products, string filePath)
        {
            try
            {
                var lines = products.Select(p =>
                    $"{p.Name} / {p.Price} / {p.Quantity} / {p.Store}");
                File.WriteAllLines(filePath, lines);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving: {ex.Message}");
            }
        }

        private static void CreateSampleData(string filePath)
        {
            try
            {
                File.WriteAllLines(filePath, new[]
                {
                    "Rice 1 kg / 120.11 / 54 / Magnit",
                    "Ballpoint pen / 23.00 / 15 / Pencil Mall",
                    "Notebook 12 sheets / 15.00 / 200 / GeoBook",
                    "Notebook 60 sheets / 90.70 / 300 / GeoBook",
                    "Cake 1 kg / 450 / 4 / Magnit",
                    "Milk 1 liter / 80.50 / 25 / Magnit",
                    "Programming book / 1500.00 / 3 / GeoBook",
                    "Instant coffee / 350.00 / 10 / Pencil Mall"
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating sample data: {ex.Message}");
            }
        }
    }
}