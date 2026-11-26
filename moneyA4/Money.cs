namespace money;
public class Money
{
    private int rupees;
    private int paise;

    public Money()
    {
        rupees = 0;
        paise = 0;
    }
    public Money(int rupees, int paise)
    {
        this.rupees = rupees + paise / 100;
        this.paise = paise % 100;
    }
    public int Rupees
    {
        get
        {
            return rupees;
        }
        set
        {
            this.rupees = value;
        }
    }
    public int Paise
    {
        get
        {
            return paise;
        }
        set
        {
            this.rupees += value / 100;
            this.paise = value % 100;
        }
    }

    public static Money operator +(Money m, Money n)
    {
        int rupee = m.rupees + n.rupees;
        int paise = m.paise + n.paise;
        return new Money(rupee, paise);
    }
    public static Money operator -(Money m, Money n)
    {
        int rupee = m.rupees - n.rupees;
        int paise = m.paise - n.paise;
        return new Money(rupee, paise);
    }

    public static Money operator ++(Money m)
    {
        int rupee = m.rupees + 1;
        int paise = m.paise;
        return new Money(rupee, paise);
    }
     public static Money operator --(Money m)
    {
        int rupee = m.rupees - 1;
        int paise = m.paise;
        return new Money(rupee, paise);
    }

}