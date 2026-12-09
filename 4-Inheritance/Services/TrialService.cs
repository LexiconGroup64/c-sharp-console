namespace _4_Inheritance.Services;

public class TrialService : ICaseService
{
    public void Report(string message)
    {
        Console.WriteLine("Trial: " + message);
    }
}