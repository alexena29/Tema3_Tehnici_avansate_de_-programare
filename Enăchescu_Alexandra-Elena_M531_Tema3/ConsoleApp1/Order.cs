using Program.Interfaces;

namespace Program.Services
{
    public class Order
    {
        public ShoppingCart Cart { get; }
        public Payment PaymentMethod { get; }
        public Shippment ShippingMethod { get; }
        public Discount Discount { get; set; }

        // injector
        public Order(ShoppingCart cart, Payment payment, Shippment shipping)
        {
            Cart = cart;
            PaymentMethod = payment;
            ShippingMethod = shipping;
        }

        public void FinalizeOrder()
        {
            decimal initialTotal = Cart.CalculateTotal();
            decimal finalTotal = initialTotal;
            
            Console.WriteLine($"\n--- Finalizing Order ---");
            Console.WriteLine($"Total price: ${initialTotal}");
            if (Discount != null) 
            {
                finalTotal = Discount.ApplyDiscount(initialTotal);
                
                if (finalTotal < initialTotal)
                {
                    decimal economie = initialTotal - finalTotal;
                    Console.WriteLine($"Discount applied: -${economie}");
                }
                else
                {
                    Console.WriteLine("No discount applied.");
                }
            }
            Console.WriteLine($"Final Price: ${finalTotal}");
            PaymentMethod.ProcessPayment(finalTotal);
            ShippingMethod.ShipOrder();
            Console.WriteLine("Order completed!");
        }
    }
}
