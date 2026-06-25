using System;
using System.Threading.Tasks;
using HandsOn.DesignPatterns.Creational;
using HandsOn.DesignPatterns.Behavioral;

namespace HandsOn.DesignPatterns
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("========================================");
            Console.WriteLine("  Design Patterns Practice Examples");
            Console.WriteLine("========================================\n");

            // 4. Thread-Safe Singleton
            Console.WriteLine("--- 4. Testing Thread-Safe Singleton (DbConnectionManager) ---");
            var manager1 = DbConnectionManager.Instance;
            var manager2 = DbConnectionManager.Instance;
            
            Console.WriteLine($"Are both references equal? {ReferenceEquals(manager1, manager2)} (Expected True)");
            Console.WriteLine($"Initial available connections: {manager1.GetAvailableCount()}");

            // Simulate concurrent connection requests
            Parallel.For(0, 3, i =>
            {
                var mgr = DbConnectionManager.Instance;
                string conn = mgr.GetConnection();
                Console.WriteLine($"[Thread {Environment.CurrentManagedThreadId}] Checked out: {conn}");
                
                // Simulate database operation
                Task.Delay(50).Wait();

                mgr.ReleaseConnection(conn);
                Console.WriteLine($"[Thread {Environment.CurrentManagedThreadId}] Released: {conn}");
            });

            Console.WriteLine($"Final available connections: {manager1.GetAvailableCount()}\n");

            // 5. Factory Method Pattern
            Console.WriteLine("--- 5. Testing Factory Method Pattern ---");
            NotificationSender sender;

            // Sender for Emails
            sender = new EmailNotificationSender();
            sender.Notify("admin@company.com", "System CPU load exceeds 90%.");

            // Sender for SMS
            sender = new SmsNotificationSender();
            sender.Notify("+1-555-0199", "Your OTP verification code is 482019.");

            // 6. Strategy Pattern
            Console.WriteLine("--- 6. Testing Strategy Pattern (ShoppingCart Payment) ---");
            var cart = new ShoppingCart();
            cart.AddItem("Surface Laptop 6", 1299.99m);
            cart.AddItem("Logitech MX Master 3S Mouse", 99.99m);

            // Pay using Credit Card Strategy
            cart.Checkout(new CreditCardPayment("1234567890123456", "John Doe"));

            // Reload and pay with PayPal Strategy
            cart.AddItem("Azure Cloud Practitioner Course", 49.00m);
            cart.Checkout(new PayPalPayment("johndoe@email.com"));

            // Reload and pay with Bitcoin Strategy
            cart.AddItem("Mechanical Keyboard", 150.00m);
            cart.Checkout(new BitcoinPayment("1A1zP1eP5QGefi2DMPTfTL5SLmv7DivfNa"));

            Console.WriteLine("========================================");
            Console.WriteLine("           All tests completed          ");
            Console.WriteLine("========================================");
        }
    }
}
