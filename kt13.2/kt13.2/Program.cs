using System;

// Пример пользовательского класса
public class Person
{
    public string Name { get; set; }
    public int Age { get; set; }

    public Person(string name, int age)
    {
        Name = name;
        Age = age;
    }

    public override string ToString()
    {
        return $"{Name} ({Age} лет)";
    }
}

class Program
{
    // Универсальный метод Swap<T> без ограничений - будет работать с любыми типами
    // кроме указателей и dynamic (они не поддерживаются в generics)
    static void Swap<T>(ref T x, ref T y)
    {
        T temp = x;
        x = y;
        y = temp;
    }

    static void Main(string[] args)
    {
        Console.WriteLine("Демонстрация метода Swap<T> для различных типов:\n");

        // 1. Для типа int (value type)
        int a = 10, b = 20;
        Console.WriteLine($"До swap: a = {a}, b = {b}");
        Swap(ref a, ref b);
        Console.WriteLine($"После swap: a = {a}, b = {b}\n");

        // 2. Для типа string (reference type)
        string str1 = "Hello", str2 = "World";
        Console.WriteLine($"До swap: str1 = '{str1}', str2 = '{str2}'");
        Swap(ref str1, ref str2);
        Console.WriteLine($"После swap: str1 = '{str1}', str2 = '{str2}'\n");

        // 3. Для пользовательского класса Person (reference type)
        Person person1 = new Person("Иван", 25);
        Person person2 = new Person("Мария", 30);
        Console.WriteLine($"До swap: person1 = {person1}, person2 = {person2}");
        Swap(ref person1, ref person2);
        Console.WriteLine($"После swap: person1 = {person1}, person2 = {person2}\n");

        // 4. Для типа DateTime (value type)
        DateTime date1 = new DateTime(2023, 1, 1);
        DateTime date2 = new DateTime(2024, 6, 15);
        Console.WriteLine($"До swap: date1 = {date1:dd.MM.yyyy}, date2 = {date2:dd.MM.yyyy}");
        Swap(ref date1, ref date2);
        Console.WriteLine($"После swap: date1 = {date1:dd.MM.yyyy}, date2 = {date2:dd.MM.yyyy}\n");

        Console.ReadLine();
    }
}