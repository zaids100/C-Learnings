namespace CSharp_Assessment;
public class HomeLoan : Loan   
{
    private double _propertyValue;
    private float _interestRate;

    public double PropertyValue { get; set; }
    public float InterestRate { get; set; }

    public double CalculateInterest()
    {
        double rate = InterestRate;

        if (LoanAmount > 8 * PropertyValue)
        {
            rate += 2;
        }

    
        return (LoanAmount * rate) / 100;
    }
}
