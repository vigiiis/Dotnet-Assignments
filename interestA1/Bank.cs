namespace Banking;

public class Bank
{
    private double principle;
    private double rate;
    private double time;

    public Bank()
    {
        principle = 0;
        rate = 0;
        time = 0;
    }
     public Bank(double p, double r, double t)
    {
        principle = p;
        rate = r;
        time = t;
    }
    public  static double SimpleInterest(double p, double r, double t)
    {
        return p * r * t / 100;
    }
    public double CompoundInterest()
    {
        return principle * Math.Pow(1 + rate / 100, time) - principle;
    }

}