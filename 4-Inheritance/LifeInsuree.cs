namespace _4_Inheritance;

public class LifeInsuree : ILifeInsuree
{
    public Person Signee { get; set; }
    public string HealthStatus { get; set; }
    public int Age { get; set; }
}