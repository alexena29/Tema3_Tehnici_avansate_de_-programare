using System;
using Program.Interfaces;

namespace Program.Strategies
{
    public class Card : Payment {
        public void ProcessPayment(decimal amount) => Console.WriteLine($"Paid ${amount} via Credit Card.");
    }

    public class VisaCard : Payment {
        public void ProcessPayment(decimal amount) => Console.WriteLine($"Paid ${amount} via Visa Card.");
    }

    public class Paypal : Payment {
        public void ProcessPayment(decimal amount) => Console.WriteLine($"Paid ${amount} via Paypal.");
    }
}
