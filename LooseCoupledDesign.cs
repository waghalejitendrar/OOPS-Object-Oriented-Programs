using System;
using System.Collections.Generic;

// Interfaces define contracts
interface IMessageService
{
    void SendMessage(string to, string body);
}

interface IPaymentGateway
{
    bool ProcessPayment(string userId, decimal amount);
}

// Concrete implementations can be swapped freely
class EmailService : IMessageService
{
    public void SendMessage(string to, string body) =>
        Console.WriteLine($"  [Email] To: {to} | Body: {body}");
}

class SmsService : IMessageService
{
    public void SendMessage(string to, string body) =>
        Console.WriteLine($"  [SMS] To: {to} | Body: {body}");
}

class StripePayment : IPaymentGateway
{
    public bool ProcessPayment(string userId, decimal amount)
    {
        Console.WriteLine($"  [Stripe] Charged ${amount} to user {userId}");
        return true;
    }
}

class PayPalPayment : IPaymentGateway
{
    public bool ProcessPayment(string userId, decimal amount)
    {
        Console.WriteLine($"  [PayPal] Charged ${amount} to user {userId}");
        return true;
    }
}

// High-level module depends only on interfaces, not concrete classes
class OrderProcessor
{
    private readonly IMessageService _messageService;
    private readonly IPaymentGateway _paymentGateway;

    public OrderProcessor(IMessageService messageService, IPaymentGateway paymentGateway)
    {
        _messageService = messageService;
        _paymentGateway = paymentGateway;
    }

    public void ProcessOrder(string userId, string email, decimal amount)
    {
        Console.WriteLine($"Processing order for user: {userId}");

        bool paid = _paymentGateway.ProcessPayment(userId, amount);
        if (paid)
        {
            _messageService.SendMessage(email, $"Payment of ${amount} confirmed!");
            Console.WriteLine("  Order completed successfully.");
        }
    }
}

class LooseCoupledDesign
{
    static void Main()
    {
        Console.WriteLine("=== Configuration 1: Email + Stripe ===");
        var processor1 = new OrderProcessor(new EmailService(), new StripePayment());
        processor1.ProcessOrder("U001", "alice@mail.com", 99.99m);

        Console.WriteLine();

        Console.WriteLine("=== Configuration 2: SMS + PayPal ===");
        var processor2 = new OrderProcessor(new SmsService(), new PayPalPayment());
        processor2.ProcessOrder("U002", "+1234567890", 49.99m);
    }
}
