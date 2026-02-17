using System;
using System.Text.RegularExpressions;

class BankAccount
{
    private string _accountHolder;
    private double _balance;
    private string _email;

    public string AccountHolder
    {
        get => _accountHolder;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Account holder name cannot be empty");
            _accountHolder = value.Trim();
        }
    }

    public double Balance
    {
        get => _balance;
        private set
        {
            if (value < 0)
                throw new ArgumentException("Balance cannot be negative");
            _balance = value;
        }
    }

    public string Email
    {
        get => _email;
        set
        {
            if (string.IsNullOrEmpty(value) || !Regex.IsMatch(value, @"^[\w.\-]+@[\w.\-]+\.\w{2,}$"))
                throw new ArgumentException("Invalid email format");
            _email = value;
        }
    }

    public BankAccount(string accountHolder, double balance, string email)
    {
        AccountHolder = accountHolder;
        Balance = balance;
        Email = email;
    }

    public void Deposit(double amount)
    {
        if (amount <= 0) throw new ArgumentException("Deposit amount must be positive");
        Balance += amount;
        Console.WriteLine($"Deposited: {amount} | New balance: {Balance}");
    }

    public void Withdraw(double amount)
    {
        if (amount <= 0) throw new ArgumentException("Withdrawal amount must be positive");
        if (amount > Balance) throw new ArgumentException("Insufficient funds");
        Balance -= amount;
        Console.WriteLine($"Withdrawn: {amount} | New balance: {Balance}");
    }

    public override string ToString() =>
        $"BankAccount{{holder='{AccountHolder}', balance={Balance}, email='{Email}'}}";
}

class EncapsulationValidation
{
    static void Main()
    {
        BankAccount account = new BankAccount("Alice", 1000, "alice@example.com");
        Console.WriteLine(account);

        account.Deposit(500);
        account.Withdraw(200);

        try { account.AccountHolder = ""; }
        catch (ArgumentException e) { Console.WriteLine("Caught: " + e.Message); }

        try { account.Email = "invalid-email"; }
        catch (ArgumentException e) { Console.WriteLine("Caught: " + e.Message); }

        try { account.Withdraw(5000); }
        catch (ArgumentException e) { Console.WriteLine("Caught: " + e.Message); }
    }
}
