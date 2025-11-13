using System;

class Program
{
    static T Max<T>(T x, T y) where T : IComparable<T>
    {
    
        return x.CompareTo(y) >= 0 ? x : y;
    }

    static void Main(string[] args)
    {
   
        int a = 10, b = 20;
        int maxInt = Max(a, b);
        Console.WriteLine($"Максимум из {a} и {b}: {maxInt}");

        string str1 = "apple", str2 = "banana";
        string maxString = Max(str1, str2);
        Console.WriteLine($"Максимум из '{str1}' и '{str2}': '{maxString}'");

        DateTime date1 = new DateTime(2023, 1, 1);
        DateTime date2 = new DateTime(2023, 12, 31);
        DateTime maxDate = Max(date1, date2);
        Console.WriteLine($"Максимум из {date1:dd.MM.yyyy} и {date2:dd.MM.yyyy}: {maxDate:dd.MM.yyyy}");

        double d1 = 3.14, d2 = 2.71;
        double maxDouble = Max(d1, d2);
        Console.WriteLine($"Максимум из {d1} и {d2}: {maxDouble}");

        decimal dec1 = 100.50m, dec2 = 200.75m;
        decimal maxDecimal = Max(dec1, dec2);
        Console.WriteLine($"Максимум из {dec1} и {dec2}: {maxDecimal}");

        Console.ReadLine();
    }
}