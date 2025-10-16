
using System;

class Person
{
    int age;
    public static int reyireAge = 65;
    public Person(int age)
    {
        this.age = age;
    }
    public void Checkage()
    {
        if (age >= reyireAge)
        {
            Console.WriteLine("Ты пенсия");
        }
        else
        {
            Console.WriteLine($"До пенсии тебе: {reyireAge - age}");
        }
    }
}

