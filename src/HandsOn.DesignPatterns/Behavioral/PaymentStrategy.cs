using System;
using System.Collections.Generic;

namespace HandsOn.DesignPatterns.Behavioral
{
    // Strategy Interface
    public interface IPaymentStrategy
    {
        bool ProcessPayment(decimal amount);
    }

    // Concrete Strategy A: Credit Card
    public class CreditCardPayment : IPaymentStrategy
    {
        private readonly string _cardNumber;
        private readonly string _cardHolderName;

        public CreditCardPayment(string cardNumber, string cardHolderName)
        {
            _cardNumber = cardNumber;
            _cardHolderName = cardHolderName;
        }

        public bool ProcessPayment(decimal amount)
        {
            Console.WriteLine($"[Stripe SDK] Processing Credit Card payment of ${amount:F2} for holder: {_cardHolderName}...");
            string maskedCard = $"XXXX-XXXX-XXXX-{_cardNumber.Substring(Math.Max(0, _cardNumber.Length - 4))}";
            Console.WriteLine($"[Stripe SDK] Transaction approved using card: {maskedCard}.");
            return true;
        }
    }

    // Concrete Strategy B: PayPal
    public class PayPalPayment : IPaymentStrategy
    {
        private readonly string _email;

        public PayPalPayment(string email)
        {
            _email = email;
        }

        public bool ProcessPayment(decimal amount)
        {
            Console.WriteLine($"[PayPal API] Redirecting to PayPal portal for user {_email}...");
            Console.WriteLine($"[PayPal API] Charge of ${amount:F2} successfully authorized.");
            return true;
        }
    }

    // Concrete Strategy C: Bitcoin (Crypto)
    public class BitcoinPayment : IPaymentStrategy
    {
        private readonly string _walletAddress;

        public BitcoinPayment(string walletAddress)
        {
            _walletAddress = walletAddress;
        }

        public bool ProcessPayment(decimal amount)
        {
            Console.WriteLine($"[Blockchain Engine] Generating invoice for address: {_walletAddress}...");
            Console.WriteLine($"[Blockchain Engine] Payment verified for ${amount:F2} equivalent BTC.");
            return true;
        }
    }

    // Context Class
    public class ShoppingCart
    {
        private readonly List<Item> _items = new List<Item>();

        public void AddItem(string name, decimal price)
        {
            _items.Add(new Item(name, price));
        }

        public decimal CalculateTotal()
        {
            decimal total = 0;
            foreach (var item in _items)
            {
                total += item.Price;
            }
            return total;
        }

        public void Checkout(IPaymentStrategy paymentStrategy)
        {
            decimal totalAmount = CalculateTotal();
            if (totalAmount <= 0)
            {
                Console.WriteLine("Cannot checkout. Cart is empty!");
                return;
            }

            Console.WriteLine($"--- Shopping Cart Checkout ---");
            Console.WriteLine("Itemized List:");
            foreach (var item in _items)
            {
                Console.WriteLine($" - {item.Name}: ${item.Price:F2}");
            }
            Console.WriteLine($"Grand Total: ${totalAmount:F2}");

            bool success = paymentStrategy.ProcessPayment(totalAmount);
            if (success)
            {
                Console.WriteLine("Checkout Status: Success! Thank you for your order.\n");
                _items.Clear();
            }
            else
            {
                Console.WriteLine("Checkout Status: Failed payment. Please try again.\n");
            }
        }
    }

    public class Item
    {
        public string Name { get; }
        public decimal Price { get; }

        public Item(string name, decimal price)
        {
            Name = name;
            Price = price;
        }
    }
}
