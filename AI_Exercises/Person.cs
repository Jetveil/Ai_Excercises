using System;

namespace AI_Exercises;

public class Person
{
    public string name;
    public int age;


    public Person() : this("Undefined")
    {
    }

    public Person(string name) : this(name, 0)
    {
    }

    public Person(string name, int age)
    {
        this.name = name;
        this.age = age;
    }


    public void Print()
    {
        Console.WriteLine($"Name: {name}, Age: {age}");
    }
}