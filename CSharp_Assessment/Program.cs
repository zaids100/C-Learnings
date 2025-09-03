namespace CSharp_Assessment;
public class Program
{
    public static void Main(string[] args)
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine("\n==== Loan Calculator ====");
            Console.Write("Loan ID : ");
            string loanId = Console.ReadLine();

            Console.Write("Customer Name : ");
            string customerName = Console.ReadLine();

            Console.Write("Loan Amount : ");
            double loanAmount = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Select Loan Type:");
            Console.WriteLine("1. Home Loan");
            Console.WriteLine("2. Personal Loan");
            Console.WriteLine("3. Exit");
            Console.Write("Enter option: ");

            int opt = Convert.ToInt32(Console.ReadLine());
            double interest = 0;

            switch (opt)
            {
                case 1:
                    HomeLoan homeLoan = new HomeLoan
                    {
                        LoanId = loanId,
                        CustomerName = customerName,
                        LoanAmount = loanAmount
                    };

                    Console.Write("Property Value : ");
                    homeLoan.PropertyValue = Convert.ToDouble(Console.ReadLine());

                    Console.Write("Interest Rate : ");
                    homeLoan.InterestRate = float.Parse(Console.ReadLine());

                    interest = ProcessLoan(homeLoan, opt);
                    Console.WriteLine($"Calculated Interest : {interest}");
                    break;

                case 2:
                    PersonalLoan personalLoan = new PersonalLoan
                    {
                        LoanId = loanId,
                        CustomerName = customerName,
                        LoanAmount = loanAmount
                    };

                    Console.Write("Salary : ");
                    personalLoan.Salary = Convert.ToDouble(Console.ReadLine());

                    Console.Write("Number of Years : ");
                    personalLoan.NoOfYears = Convert.ToInt32(Console.ReadLine());

                    interest = ProcessLoan(personalLoan, opt);
                    Console.WriteLine($"Calculated Interest : {interest}");
                    break;

                case 3:
                    running = false;
                    Console.WriteLine("Exiting Loan Calculator. Goodbye!");
                    break;

                default:
                    Console.WriteLine("Invalid option. Please try again.");
                    break;
            }
        }
    }

    public static double ProcessLoan(Loan loan, int opt)
    {
        switch (opt)
        {
            case 1 when loan is HomeLoan homeLoan:
                return homeLoan.CalculateInterest();

            case 2 when loan is PersonalLoan personalLoan:
                return personalLoan.CalculateInterest();

            default:
                return 0;
        }
    }
}
