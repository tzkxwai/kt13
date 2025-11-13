using System;

// Пользовательский класс Book
public class Book
{
    public string Title { get; set; }
    public string Author { get; set; }
    public int Year { get; set; }

    public Book(string title, string author, int year)
    {
        Title = title;
        Author = author;
        Year = year;
    }

    // Переопределяем метод ToString()
    public override string ToString()
    {
        return $"'{Title}' - {Author} ({Year})";
    }
}

class Program
{
    // Обобщенный метод Print<T> с ограничением where T : class
    static void Print<T>(T[] array) where T : class
    {
        if (array == null || array.Length == 0)
        {
            Console.WriteLine("Массив пуст");
            return;
        }

        // Выводим элементы массива, разделенные запятыми
        for (int i = 0; i < array.Length; i++)
        {
            Console.Write(array[i]?.ToString());
            if (i < array.Length - 1)
            {
                Console.Write(", ");
            }
        }
        Console.WriteLine();
    }

    static void Main(string[] args)
    {
        Console.WriteLine("=== Демонстрация обобщенного метода Print<T> ===\n");

        // 1. Для типа string
        string[] fruits = { "яблоко", "банан", "апельсин", "виноград" };
        Console.WriteLine("1. Массив строк (fruits):");
        Print(fruits);
        Console.WriteLine();

        // 2. Для пользовательского класса Book
        Book[] library = {
            new Book("Война и мир", "Лев Толстой", 1869),
            new Book("Преступление и наказание", "Федор Достоевский", 1866),
            new Book("Мастер и Маргарита", "Михаил Булгаков", 1967)
        };
        Console.WriteLine("2. Массив книг (library):");
        Print(library);
        Console.WriteLine();

        // 3. Для типа object
        object[] mixedObjects = { "текстовая строка", 42, 3.14, true };
        Console.WriteLine("3. Массив объектов разных типов (mixedObjects):");
        Print(mixedObjects);
        Console.WriteLine();

        // 4. Массив с null-элементами
        string[] withNulls = { "первый", null, "третий", null, "пятый" };
        Console.WriteLine("4. Массив строк с null-элементами:");
        Print(withNulls);
        Console.WriteLine();

        // 5. Пустой массив
        string[] empty = new string[0];
        Console.WriteLine("5. Пустой массив:");
        Print(empty);
        Console.WriteLine();

        // 6. Массив с одним элементом
        string[] single = { "один элемент" };
        Console.WriteLine("6. Массив с одним элементом:");
        Print(single);
        Console.WriteLine();

        Console.WriteLine("=== Демонстрация завершена ===");
    }
}