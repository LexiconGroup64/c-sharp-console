namespace _4_Inheritance.Adapter;

public class MonthlyAccountAdapter : IAnalysis
{
    private MonthlyAccount _monthlyAccount;
    public decimal GetCashLiquidity()
    {
        return _monthlyAccount.GetMonthlyLiquidity().Cash;
    }

    public MonthlyAccountAdapter(MonthlyAccount account)
    {
        _monthlyAccount = account;
    }
}