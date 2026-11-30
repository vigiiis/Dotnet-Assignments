using delegateA5;

class Summation
{
    public int SumOfAny(int lower, int higher , NumberCheck check)
    {
        int sum = 0;
        for(int i = lower ; i<=higher; i++)
        {
            if (check(i))
            {
                sum += i;
            }
            
        }
        return sum;
    }
}