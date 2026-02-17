using System;

abstract class Notification
{
    public abstract void Send(string message);
}

class EmailNotification : Notification
{
    public override void Send(string message) =>
        Console.WriteLine($"[EMAIL] Sending: {message}");
}

class SmsNotification : Notification
{
    public override void Send(string message) =>
        Console.WriteLine($"[SMS] Sending: {message}");
}

class PushNotification : Notification
{
    public override void Send(string message) =>
        Console.WriteLine($"[PUSH] Sending: {message}");
}

static class NotificationFactory
{
    public static Notification Create(string type)
    {
        return type.ToLower() switch
        {
            "email" => new EmailNotification(),
            "sms"   => new SmsNotification(),
            "push"  => new PushNotification(),
            _       => throw new ArgumentException($"Unknown notification type: {type}")
        };
    }
}

class FactoryPattern
{
    static void Main()
    {
        string[] types = { "email", "sms", "push" };

        foreach (string type in types)
        {
            Notification notification = NotificationFactory.Create(type);
            notification.Send($"Hello via {type}!");
        }

        Console.WriteLine();

        // Invalid type demo
        try
        {
            NotificationFactory.Create("pigeon");
        }
        catch (ArgumentException e)
        {
            Console.WriteLine("Caught: " + e.Message);
        }
    }
}
