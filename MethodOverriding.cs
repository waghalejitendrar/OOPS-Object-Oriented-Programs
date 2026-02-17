using System;

class Animal
{
    public virtual void Sound() => Console.WriteLine("Animal makes a sound");
    public virtual string Info() => "I am an animal";
}

class Dog : Animal
{
    public override void Sound() => Console.WriteLine("Dog barks");
    public override string Info() => "I am a dog";
}

class Cat : Animal
{
    public override void Sound() => Console.WriteLine("Cat meows");
    public override string Info() => "I am a cat";
}

class MethodOverriding
{
    static void Main()
    {
        Animal animal = new Animal();
        Animal dog = new Dog();
        Animal cat = new Cat();

        animal.Sound();
        dog.Sound();
        cat.Sound();

        Console.WriteLine(animal.Info());
        Console.WriteLine(dog.Info());
        Console.WriteLine(cat.Info());
    }
}
