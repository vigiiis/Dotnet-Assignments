using Banking;
using System;
using System.ComponentModel;
using System.Security.AccessControl;
class Program
{
    public static void Main()
    {
        Console.WriteLine("Enter Principle, Rate, Time ");
        double a = Convert.ToDouble(Console.ReadLine());
        double b = Convert.ToDouble(Console.ReadLine());
        double c = Convert.ToDouble(Console.ReadLine());
        Bank d = new Bank(a, b, c);
        Console.WriteLine($"Compound Interest is {d.CompoundInterest()}");
        Console.WriteLine($"Simple Interest is {Bank.SimpleInterest(a, b, c)}");

    }
}