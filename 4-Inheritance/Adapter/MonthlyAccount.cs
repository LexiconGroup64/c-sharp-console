namespace _4_Inheritance.Adapter;

public class MonthlyAccount
{
    public Liquidity GetMonthlyLiquidity()
    {
        return new Liquidity();
    }
    
}