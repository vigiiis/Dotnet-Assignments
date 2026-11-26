using money;
using System;

class Program
{
    public static void Main()
    {
        Money m1 = new Money();
        Money m2 = new Money(100, 50);
        Money m3 = new Money(50, 75);

        Console.WriteLine("Default Constructor:");
        Console.WriteLine($"{m1.Rupees} Rupees and {m1.Paise} Paise");

        Console.WriteLine("\nParameterized Constructor:");
        Console.WriteLine($"{m2.Rupees} Rupees and {m2.Paise} Paise");
        Console.WriteLine($"{m3.Rupees} Rupees and {m3.Paise} Paise");

        Money m4 = m2 + m3;
        Console.WriteLine("\nAddition:");
        Console.WriteLine($"{m4.Rupees} Rupees and {m4.Paise} Paise");

        Money m5 = m2 - m3;
        Console.WriteLine("\nSubtraction:");
        Console.WriteLine($"{m5.Rupees} Rupees and {m5.Paise} Paise");

        m2++;
        Console.WriteLine("\nIncrement (m2++):");
        Console.WriteLine($"{m2.Rupees} Rupees and {m2.Paise} Paise");

        m2--;
        Console.WriteLine("\nDecrement (m2--):");
        Console.WriteLine($"{m2.Rupees} Rupees and {m2.Paise} Paise");

        Console.WriteLine("\nAccessor Properties:");
        Console.WriteLine("Rupees: " + m2.Rupees);
        Console.WriteLine("Paise: " + m2.Paise);

        m2.Rupees = 200;
        m2.Paise = 150;

        Console.WriteLine("\nAfter Property Assignment:");
        Console.WriteLine($"{m2.Rupees} Rupees and {m2.Paise} Paise");
    }
}
