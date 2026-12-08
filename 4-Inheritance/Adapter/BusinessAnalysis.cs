namespace _4_Inheritance.Adapter;

public class BusinessAnalysis : IAnalysis
{
    public decimal GetCashLiquidity()
    {
        return 18.90m;
    }
}