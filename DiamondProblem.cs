using System;

interface IInterfaceA
{
    void DoWork() => Console.WriteLine("Default work from InterfaceA");
    void Greet() => Console.WriteLine("Hello from InterfaceA");
}

interface IInterfaceB
{
    void DoWork() => Console.WriteLine("Default work from InterfaceB");
    void Greet() => Console.WriteLine("Hello from InterfaceB");
}

class DiamondClass : IInterfaceA, IInterfaceB
{
    // Resolving diamond conflict by providing explicit implementations
    void IInterfaceA.DoWork() => Console.WriteLine("DoWork via InterfaceA");
    void IInterfaceB.DoWork() => Console.WriteLine("DoWork via InterfaceB");

    void IInterfaceA.Greet() => Console.WriteLine("Greet via InterfaceA");
    void IInterfaceB.Greet() => Console.WriteLine("Greet via InterfaceB");

    public void DoAllWork()
    {
        Console.WriteLine("--- Calling through InterfaceA ---");
        ((IInterfaceA)this).DoWork();
        ((IInterfaceA)this).Greet();

        Console.WriteLine("--- Calling through InterfaceB ---");
        ((IInterfaceB)this).DoWork();
        ((IInterfaceB)this).Greet();
    }
}

class DiamondProblem
{
    static void Main()
    {
        DiamondClass obj = new DiamondClass();
        obj.DoAllWork();
    }
}
