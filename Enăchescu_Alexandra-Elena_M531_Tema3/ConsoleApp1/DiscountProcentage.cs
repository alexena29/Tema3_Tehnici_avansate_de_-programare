using Program.Interfaces;

namespace Program.Strategies
{
    public class DiscountProcentage : Discount {
        public decimal ApplyDiscount(decimal total)
        {
            if (total >= 1000)
            {
                Console.WriteLine("[Discount] A 25% discount has been applied to orders of $1000 or more!");
                return total * 0.75m; // 25% reducere
            }
            else if (total >= 500)
            {
                Console.WriteLine("[Discount] A 10% discount has been applied to orders of $500 or more!");
                return total * 0.90m; // 10% reducere
            }

            return total; 
        }
    }
}
