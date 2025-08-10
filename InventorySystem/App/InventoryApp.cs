using System;
using InventorySystem.Models;
using InventorySystem.Services;

namespace InventorySystem.App
{
    public class InventoryApp
    {
        private readonly InventoryLogger<InventoryItem> _logger;

        public InventoryApp(string filePath)
        {
            _logger = new InventoryLogger<InventoryItem>(filePath);
        }

        public void SeedSampleData()
        {
            _logger.Add(new InventoryItem(1, "Cement Bags", 100, DateTime.Now));
            _logger.Add(new InventoryItem(2, "Iron Rods", 50, DateTime.Now));
            _logger.Add(new InventoryItem(3, "Paint Buckets", 25, DateTime.Now));
            _logger.Add(new InventoryItem(4, "Nails Pack", 500, DateTime.Now));
            Console.WriteLine("Sample data seeded.");
        }

        public void SaveData()
        {
            _logger.SaveToFile();
        }

        public void LoadData()
        {
            _logger.LoadFromFile();
        }

        public void PrintAllItems()
        {
            var items = _logger.GetAll();
            if (items.Count == 0)
            {
                Console.WriteLine("No inventory items found.");
                return;
            }

            Console.WriteLine("Inventory Items:");
            foreach (var item in items)
            {
                Console.WriteLine($"ID: {item.Id}, Name: {item.Name}, Quantity: {item.Quantity}, Date Added: {item.DateAdded}");
            }
        }
    }
}
