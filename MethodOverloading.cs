using System;

class Calculator
{
    public int Add(int a, int b) => a + b;

    public double Add(double a, double b) => a + b;

    public int Add(int a, int b, int c) => a + b + c;

    public string Add(string a, string b) => a + b;
}

class MethodOverloading
{
    static void Main()
    {
        Calculator calc = new Calculator();

        Console.WriteLine("Add(2, 3)             = " + calc.Add(2, 3));
        Console.WriteLine("Add(2.5, 3.5)         = " + calc.Add(2.5, 3.5));
        Console.WriteLine("Add(1, 2, 3)          = " + calc.Add(1, 2, 3));
        Console.WriteLine("Add(\"Hello\", \" World\") = " + calc.Add("Hello", " World"));
    }
}
