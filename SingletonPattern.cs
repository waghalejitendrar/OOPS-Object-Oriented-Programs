using System;
using System.Threading;
using System.Threading.Tasks;

sealed class DatabaseConnection
{
    private static readonly Lazy<DatabaseConnection> _instance =
        new Lazy<DatabaseConnection>(() => new DatabaseConnection(), LazyThreadSafetyMode.ExecutionAndPublication);

    public string ConnectionId { get; }

    private DatabaseConnection()
    {
        ConnectionId = Guid.NewGuid().ToString()[..8];
        Console.WriteLine($"[{ConnectionId}] Database connection created (Thread: {Thread.CurrentThread.ManagedThreadId})");
    }

    public static DatabaseConnection Instance => _instance.Value;

    public void Query(string sql)
    {
        Console.WriteLine($"[{ConnectionId}] Executing on Thread {Thread.CurrentThread.ManagedThreadId}: {sql}");
    }
}

class SingletonPattern
{
    static void Main()
    {
        Console.WriteLine("--- Accessing singleton from multiple threads ---");

        Task[] tasks = new Task[5];
        for (int i = 0; i < tasks.Length; i++)
        {
            int taskId = i;
            tasks[i] = Task.Run(() =>
            {
                var db = DatabaseConnection.Instance;
                db.Query($"SELECT * FROM table_{taskId}");
            });
        }
        Task.WaitAll(tasks);

        Console.WriteLine();
        Console.WriteLine("--- Verifying same instance ---");
        var db1 = DatabaseConnection.Instance;
        var db2 = DatabaseConnection.Instance;
        Console.WriteLine($"Same instance? {ReferenceEquals(db1, db2)}");
    }
}
