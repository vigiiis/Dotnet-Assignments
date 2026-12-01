namespace LoanLib;
public class HomeLoan : Loan , IDiscount
{
    public override float GetRate()
    {
       return principle <= 2000000 ? 10 : 11;
    }
    public double GetDiscount()
    {
        return GetEmi() * 0.05;
    }

}