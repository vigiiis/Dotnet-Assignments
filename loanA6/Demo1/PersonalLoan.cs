namespace LoanLib;
public class PersonalLoan : Loan , ITax
{
    public override float GetRate()
    {
       return principle <= 500000 ? 15 : 16;
    }
    public double GetTax()
    {
        return GetEmi() * 0.10;
    }

}