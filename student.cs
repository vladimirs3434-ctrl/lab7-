using System;

class Student
{
    public string name;
    public int age;
    public string group;

    public Student()
    {
        Console.WriteLine("Создание студента");
        name = "Unknown";
        age = 18;
        group = "Unknown";
    }
    public Student(string yourname)
    {
        Console.WriteLine("Создание студента");
        name = yourname;
        age = 18;
        group = "Unknown";
    }
    public Student(string yourname, int yourage)
    {
        Console.WriteLine("Создание студента");
        name = yourname;
        age = yourage;
        group = "Unknown";
    }
    public Student(string yourname, int yourage, string yourgroup)
    {
        Console.WriteLine("Создание студента");
        name = yourname;
        age = yourage;
        group = yourgroup;
    }
    public void PrintInfo()
    {
        Console.WriteLine($"name - {name}");
        Console.WriteLine($"age - {age}");
        Console.WriteLine($"group - {group}");
    }
    public bool IsAdult()
    {
        return age >= 18;
    }
}