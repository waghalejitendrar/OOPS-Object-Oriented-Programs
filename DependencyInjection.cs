using System;

// Abstraction
interface ILogger
{
    void Log(string message);
}

// Concrete implementations
class ConsoleLogger : ILogger
{
    public void Log(string message) =>
        Console.WriteLine($"[CONSOLE] {DateTime.Now:HH:mm:ss} - {message}");
}

class FileLogger : ILogger
{
    public void Log(string message) =>
        Console.WriteLine($"[FILE] {DateTime.Now:HH:mm:ss} - {message} (written to log.txt)");
}

// Service that depends on ILogger via constructor injection
class OrderService
{
    private readonly ILogger _logger;

    // Constructor Injection
    public OrderService(ILogger logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public void PlaceOrder(string item, int quantity)
    {
        _logger.Log($"Placing order: {quantity}x {item}");
        // business logic here...
        _logger.Log($"Order placed successfully for {quantity}x {item}");
    }

    public void CancelOrder(string orderId)
    {
        _logger.Log($"Cancelling order: {orderId}");
        _logger.Log($"Order {orderId} cancelled");
    }
}

class DependencyInjection
{
    static void Main()
    {
        Console.WriteLine("--- Using ConsoleLogger ---");
        ILogger consoleLogger = new ConsoleLogger();
        OrderService service1 = new OrderService(consoleLogger);
        service1.PlaceOrder("Laptop", 1);

        Console.WriteLine();

        Console.WriteLine("--- Using FileLogger ---");
        ILogger fileLogger = new FileLogger();
        OrderService service2 = new OrderService(fileLogger);
        service2.PlaceOrder("Mouse", 3);
        service2.CancelOrder("ORD-1001");
    }
}
