namespace _4_Inheritance.Strategy;

public class SocraticDialogueStrategy : ILearningStrategy
{
    public List<string> Elaborate(List<string> concepts)
    {
        List<string> result = new List<string>();
        foreach (string concept in concepts)
        {
            result.Add(concept + " is natural, isn't it?");
        }

        return result;
    }
}