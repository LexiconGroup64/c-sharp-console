namespace _4_Inheritance.Observer;

public class MatchScore : IObservable<string>
{
    private readonly List<IObserver<string>> observers = new();
    public IDisposable Subscribe(IObserver<string> observer)
    {
        observers.Add(observer);
        return new MatchScoreUnsubscriber();
    }

    public void SendScore(string score)
    {
        foreach (var observer in observers)
        {
            observer.OnNext(score);
        }
    }
}