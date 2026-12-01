
using LoanLib;
using System;

public class Program
{
    
    public static double GetTotalEmi(Loan[] loans)
    {
        double totalEmi = 0;
        foreach (Loan a in loans)
        {
            totalEmi += a.GetEmi();
        }
        return totalEmi;
    }

    public static double GetTotalDiscount(Loan[] loans)
    {
        double totalDiscount = 0;

        foreach (Loan a in loans)
        {
            if (a is IDiscount discount)
            {
                totalDiscount += discount.GetDiscount();
            }
        }

        return totalDiscount;
    }

    public static double GetTotalTax(Loan[] loans)
    {
        double totalTax = 0;

        foreach (Loan a in loans)
        {
            if (a is ITax tax)
            {
                totalTax += tax.GetTax();
            }
        }

        return totalTax;
    }

    public static void Main(string[] args)
    {
        HomeLoan h1 = new HomeLoan();
        PersonalLoan p1 = new PersonalLoan();

        HomeLoan h2 = new HomeLoan();
        PersonalLoan p2 = new PersonalLoan();

        p1.Period = 2;
        h1.Period = 3;

        p1.Principle = 200000;
        h1.Principle = 900340;

        p2.Period = 2;
        h2.Period = 5;

        p2.Principle = 2001210;
        h2.Principle = 204532;


        Loan[] loans = { p1, p2, h1, h2 };

        Console.WriteLine($"Personal Loan 1");
        Console.WriteLine($"EMI  = {p1.GetEmi()}");
        Console.WriteLine($"Rate = {p1.GetRate()}");

        Console.WriteLine();

        Console.WriteLine($"Personal Loan 2");
        Console.WriteLine($"EMI  = {p2.GetEmi()}");
        Console.WriteLine($"Rate = {p2.GetRate()}");

        Console.WriteLine();

        Console.WriteLine($"Home Loan 1");
        Console.WriteLine($"EMI  = {h1.GetEmi()}");
        Console.WriteLine($"Rate = {h1.GetRate()}");

        Console.WriteLine();

        Console.WriteLine($"Home Loan 2");
        Console.WriteLine($"EMI  = {h2.GetEmi()}");
        Console.WriteLine($"Rate = {h2.GetRate()}");

        Console.WriteLine();

        Console.WriteLine($"Total EMI      = {GetTotalEmi(loans)}");
        Console.WriteLine($"Total Tax      = {GetTotalTax(loans)}");
        Console.WriteLine($"Total Discount = {GetTotalDiscount(loans)}");
    }
}
