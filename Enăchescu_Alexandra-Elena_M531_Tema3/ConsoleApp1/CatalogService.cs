using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Program.Models;

namespace Program.Services
{
    public static class CatalogService
    {
        private const string FileName = "products.json";

        public static List<Product> Load()
        {
            if (!File.Exists(FileName)) return new List<Product>();
            string json = File.ReadAllText(FileName);
            return JsonSerializer.Deserialize<List<Product>>(json) ?? new List<Product>();
        }

        public static void Save(List<Product> catalog)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(catalog, options);
            File.WriteAllText(FileName, json);
        }
    }
}
