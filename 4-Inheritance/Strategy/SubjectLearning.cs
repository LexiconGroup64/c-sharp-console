namespace _4_Inheritance.Strategy;

public class SubjectLearning
{
    private ILearningStrategy strategy;

    public void SetStrategy(string strategyChoice)
    {
        this.strategy = strategyChoice switch
        {
            "socratic" => new SocraticDialogueStrategy(),
            "case" => new CaseBasedStrategy(),
            "problem" => new ProblemBasedStrategy()
        };
    }

    public List<string> ElaborateLearning(List<string> concepts)
    {
        return strategy.Elaborate(concepts);
    }
}