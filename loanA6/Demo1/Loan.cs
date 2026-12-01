namespace LoanLib;
public abstract class Loan
{
    public double principle;
    private float period;

    public Loan()
    {
        principle = 0;
        period = 0;
    }
    public Loan(double p, float pe)
    {
        principle = p;
        period = pe;
    }
    public double Principle
    {
        get
        {
            return principle;
        }
        set
        {
            principle = value;
        }
    }
      public float Period
    {
        get
        {
            return period;
        }
        set
        {
            period = value;
        }
    }
    public abstract float GetRate();
    public double GetEmi()
    {
        return principle * (1 + this.GetRate() * period/100)/(12 * period);
    }
}
