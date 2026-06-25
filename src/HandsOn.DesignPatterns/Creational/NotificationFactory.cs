using System;

namespace HandsOn.DesignPatterns.Creational
{
    // Product Interface
    public interface INotification
    {
        void Send(string recipient, string message);
    }

    // Concrete Product A
    public class EmailNotification : INotification
    {
        public void Send(string recipient, string message)
        {
            Console.WriteLine($"[SMTP Email] Sent to: {recipient} | Subject: Alert | Body: '{message}'");
        }
    }

    // Concrete Product B
    public class SmsNotification : INotification
    {
        public void Send(string recipient, string message)
        {
            Console.WriteLine($"[SMS Gateway] Sent to: {recipient} | Text: '{message}'");
        }
    }

    // Creator (Abstract)
    public abstract class NotificationSender
    {
        // Factory Method
        public abstract INotification CreateNotification();

        // High-level business logic utilizing the product
        public void Notify(string recipient, string message)
        {
            var notification = CreateNotification();
            Console.WriteLine("Initializing dispatch mechanism...");
            notification.Send(recipient, message);
            Console.WriteLine("Dispatch complete.\n");
        }
    }

    // Concrete Creator A
    public class EmailNotificationSender : NotificationSender
    {
        public override INotification CreateNotification()
        {
            return new EmailNotification();
        }
    }

    // Concrete Creator B
    public class SmsNotificationSender : NotificationSender
    {
        public override INotification CreateNotification()
        {
            return new SmsNotification();
        }
    }
}
