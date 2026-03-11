using System;
using Program.Interfaces;

namespace Program.Strategies
{
    public class Carrier : Shippment {
        public void ShipOrder() => Console.WriteLine("Order is being shipped via DHL.");
    }

    public class FanCourier : Shippment {
        public void ShipOrder() => Console.WriteLine("Order is being shipped via FanCourier.");
    }

    public class Postman : Shippment {
        public void ShipOrder() => Console.WriteLine("Order is being shipped via PostMan.");
    }

}
