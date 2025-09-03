namespace assignment_2
{   
    public class MaxValueOfSignedByte
    {
        public void Run()
        {
            sbyte number = 125;
            Console.WriteLine($"Value of number: {number}");

            number = sbyte.MaxValue;
            Console.WriteLine($"Largest value stored in a signed byte: {number}");
        }
    }
     public class GenerateBillDetails
    {
        public void Run()
        {
            const double PizzaPrice = 200;
            const double PuffPrice = 40;
            const double PepsiPrice = 120;

            Console.Write("Enter the number of pizzas bought: ");
            int pizzas = int.Parse(Console.ReadLine() ?? "0");

            Console.Write("Enter the number of puffs bought: ");
            int puffs = int.Parse(Console.ReadLine() ?? "0");

            Console.Write("Enter the number of pepsis bought: ");
            int pepsis = int.Parse(Console.ReadLine() ?? "0");

            double costPizzas = pizzas * PizzaPrice;
            double costPuffs = puffs * PuffPrice;
            double costPepsis = pepsis * PepsiPrice;

            double total = costPizzas + costPuffs + costPepsis;
            double gst = total * 0.12;
            double cess = total * 0.05;
            double grandTotal = total + gst + cess;

            Console.WriteLine("\nBill Details");
            Console.WriteLine($"Cost of Pizzas: {costPizzas}");
            Console.WriteLine($"Cost of Puffs: {costPuffs}");
            Console.WriteLine($"Cost of Pepsis: {costPepsis}");
            Console.WriteLine($"GST 12%: {gst}");
            Console.WriteLine($"CESS 5%: {cess}");
            Console.WriteLine($"Total Price: {grandTotal}");
        }
    }
    public class BooleanResult
    {
        public void Run()
        {
            Console.Write("Enter the value for x: ");
            int x = int.Parse(Console.ReadLine() ?? "0");

            Console.Write("Enter the value for y: ");
            int y = int.Parse(Console.ReadLine() ?? "0");

            bool result = x < y;

            Console.WriteLine($"The result of whether x is less than y is {result}");
        }
    }
    public class SquareAndCube
    {
        public void Run()
        {
            Console.WriteLine("=== Square and Cube Calculator ===");
            Console.Write("Enter a number: ");

            double number = double.Parse(Console.ReadLine() ?? "0");

            double square = Math.Pow(number, 2);
            double cube = Math.Pow(number, 3);

            Console.WriteLine($"Square of {number} is {square}");
            Console.WriteLine($"Cube of {number} is {cube}");
        }
    } 
    public class RegistrationForm
    {
        public void Run()
        {
            Console.WriteLine("=== Registration Form ===");

            Console.Write("Enter your name: ");
            string name = Console.ReadLine() ?? string.Empty;

            Console.Write("Enter your email: ");
            string email = Console.ReadLine() ?? string.Empty;

            Console.Write("Enter your age: ");
            int age = int.Parse(Console.ReadLine() ?? "0");

            Console.WriteLine("\n--- Registration Details ---");
            Console.WriteLine($"Name: {name}");
            Console.WriteLine($"Email: {email}");
            Console.WriteLine($"Age: {age}");
        }
    }
    class Account
    {
        int Id;
        string? AccountType;
        double Balance;

        public Account(int Id, string AccountType, double Balance)
        {
            this.Id = Id;
            this.AccountType = AccountType;
            this.Balance = Balance;
        }

        public bool Withdraw(double Amount)
        {
            if (Balance >= Amount)
            {
                Balance -= Amount;
                return true;
            }
            else
            {
                return false;
            }
        }

        public void DisplayDetails(double Amount)
        {
            Console.WriteLine("Account Id: " + Id);
            Console.WriteLine("Account Type: " + AccountType);
            Console.WriteLine("Balance: " + Balance);
            Console.WriteLine("New Balance after withdrawal: " + (Balance - Amount));
        }

    }
    class Program
    {
        public static void ReverseSentence()
        {
            Console.WriteLine("Enter a sentence:");
            string sentence = Console.ReadLine();
            string[] words = sentence.Split(' ');
            Array.Reverse(words);
            string reversedSentence = string.Join(" ", words);
            Console.WriteLine("Reversed Sentence: " + reversedSentence);
        }
        static void Main(string[] args)
        {
            // int Id;
            // Console.WriteLine("Enter Account Id : ");
            // Id = Convert.ToInt32(Console.ReadLine());
            // Console.WriteLine("Enter Account Type : ");
            // string? AccountType = Console.ReadLine();
            // Console.WriteLine("Enter Account Balance : ");
            // double Balance = Convert.ToDouble(Console.ReadLine());
            // Console.WriteLine("Enter Amount To Withdraw : ");
            // double Amount = Convert.ToDouble(Console.ReadLine());
            // Account Ac1 = new Account(Id, AccountType, Balance);

            // if (Ac1.Withdraw(Amount))
            // {
            //     Ac1.DisplayDetails(Amount);
            // }
            // else
            // {
            //     Console.WriteLine("Insufficient balance to withdraw the amount.");

            // }
            // RegistrationForm registrationForm = new RegistrationForm();
            // registrationForm.Run();
            // SquareAndCube squareAndCube = new SquareAndCube();
            // squareAndCube.Run();
            // BooleanResult booleanResult = new BooleanResult();
            // booleanResult.Run();
            // GenerateBillDetails generateBillDetails = new GenerateBillDetails();
            // generateBillDetails.Run();
            MaxValueOfSignedByte maxValueOfSignedByte = new MaxValueOfSignedByte();
            maxValueOfSignedByte.Run();

        }
    }
}