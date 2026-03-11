using System.Collections.Generic;
using Program.Models;

namespace Program.Services
{
    public class ShoppingCart
    {
        private List<Product> _items = new List<Product>();
        public void AddProduct(Product p) => _items.Add(p);
        public decimal CalculateTotal() => _items.Sum(p => p.Price);
        public List<Product> GetItems() => _items;
    }
}
