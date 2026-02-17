using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

sealed class Student
{
    public string Name { get; }
    public int RollNumber { get; }
    private readonly List<string> _courses;
    public ReadOnlyCollection<string> Courses => _courses.AsReadOnly();

    public Student(string name, int rollNumber, List<string> courses)
    {
        Name = name;
        RollNumber = rollNumber;
        _courses = new List<string>(courses); // Deep copy
    }

    public override string ToString() =>
        $"Student{{name='{Name}', roll={RollNumber}, courses=[{string.Join(", ", _courses)}]}}";
}

class ImmutableClass
{
    static void Main()
    {
        List<string> courses = new List<string> { "Math", "Physics" };
        Student student = new Student("Bob", 101, courses);
        Console.WriteLine("Original: " + student);

        // Modifying original list doesn't affect the object
        courses.Add("Chemistry");
        Console.WriteLine("After modifying source list: " + student);

        // Trying to modify returned list throws exception
        try
        {
            student.Courses.Add("Biology");
        }
        catch (NotSupportedException)
        {
            Console.WriteLine("Cannot modify courses: NotSupportedException");
        }

        Console.WriteLine("Final: " + student);
    }
}
