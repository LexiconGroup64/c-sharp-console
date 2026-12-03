namespace _4_Inheritance.Observer;

public class Display : IObserver<string>
{
    public void OnCompleted()
    {
        throw new NotImplementedException();
    }

    public void OnError(Exception error)
    {
        throw new NotImplementedException();
    }

    public void OnNext(string value)
    {
        Console.WriteLine("Match result: " + value);
    }
}