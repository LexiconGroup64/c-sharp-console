namespace _4_Inheritance.Services;

public class CaseService : ICaseService
{
    public void Report(string message)
    {
        Console.WriteLine("Report: " + message);
    }
}