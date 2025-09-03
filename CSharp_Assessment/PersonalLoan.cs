namespace CSharp_Assessment;
public class PersonalLoan : Loan   
{
    private double _salary;
    private int _noOfYears;

    public double Salary { get; set; }
    public int NoOfYears { get; set; }

    public double CalculateInterest()
    {
        double rate = Salary < 25000 ? 12 : 10;
        return (LoanAmount * rate * NoOfYears) / 100;
    }
}
