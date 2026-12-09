using _4_Inheritance;

namespace BusinessLogic;

public class InsuranceAgent
{
    public decimal ReportLostBicycle()
    {
        Incident incident = new Incident();
        BigUndertaking undertaking = new BigUndertaking();
        return undertaking.ClaimCompensation(incident).Amount;
    }
}