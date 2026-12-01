

using _4_Inheritance;

namespace InheritanceTests;

public class InsuranceTests
{
    [Theory]
    [InlineData(true, 200)]
    [InlineData(false, 300)]
    [InlineData(false, 400f)]
    [InlineData(false, Int32.MaxValue)]
    public void LifeInsuranceChangeDataTest(bool expected, int changedData)
    {
        // Arrange
        LifeInsurance insurance = new LifeInsurance();
        
        // Act
        bool actual = insurance.ChangeData(changedData);

        // Assert
        Assert.Equal(expected, actual);
    }
    

}