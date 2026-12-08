namespace _4_Inheritance.Adapter;

public class AnalysisPreparation
{
    public IAnalysis AnalysisBase { get; set; }

    public string CashSummary()
    {
        return "This month: " + AnalysisBase.GetCashLiquidity();
    }

    public AnalysisPreparation(IAnalysis analysisBase)
    {
        AnalysisBase = analysisBase;
    }
    
}