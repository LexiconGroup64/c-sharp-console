namespace _4_Inheritance;

public interface IBigInterface
{
    bool SignUp(Person person);
    Money ClaimCompensation(Incident incident);

    bool Delete(Person person);
    Money Claim(Incident incident);

}