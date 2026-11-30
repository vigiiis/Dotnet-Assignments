using System;
class Program
{
    public static void Main(String[] args)
    {
        int lower = 1;
        int higher = 5;
        Summation s = new Summation();
        int evenSum = s.SumOfAny( lower, higher, NumberCheckLogic.EvenCheck);

        int oddSum = s.SumOfAny( lower, higher, NumberCheckLogic.Oddcheck);

        int primeSum = s.SumOfAny( lower, higher, NumberCheckLogic.PrimeCheck);

        Console.WriteLine("Even Sum  : " + evenSum);
        Console.WriteLine("Odd Sum   : " + oddSum);
        Console.WriteLine("Prime Sum : " + primeSum);
    }
}