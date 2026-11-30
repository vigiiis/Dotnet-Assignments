using System.Reflection.Metadata;
using delegateA5;
public class NumberCheckLogic
{
    public static bool EvenCheck(int num) => num % 2 == 0;
    public static bool Oddcheck(int num) => num % 2 != 0;
    public static bool PrimeCheck(int num)
    {
        if (num < 2)
        {
            return false;
        }
        int count = 0;
        for (int i = 1; i <= num; i++)
        {
            if (num % i == 0)
            {
                count++;
            }
        }
        return count == 2;
    }

}