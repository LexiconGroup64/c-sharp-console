namespace _4_Inheritance;

public interface ILifeInsuree
{
    Person Signee { get; set; }
    string HealthStatus { get; set; }
    int Age { get; set; }
}