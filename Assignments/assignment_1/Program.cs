using System;

namespace assignment_1
{
    class Question_1
    {
        string Name;
        char Grade;
        int Age;
        int MathMarks, Science, History, Total;
        double Avg;

        private int Calculate_Total_Marks()
        {
            return MathMarks + Science + History;
        }

        private double Calculate_Average_Marks()
        {
            return Math.Ceiling((MathMarks + Science + History) / 3.0);
        }

        public void Run()
        {
            Console.Write("Enter your name: ");
            Name = Console.ReadLine();

            Console.Write("Enter your age: ");
            if (!int.TryParse(Console.ReadLine(), out Age))
            {
                Console.WriteLine("Invalid age. Try again.");
                return;
            }

            Console.Write("Enter your marks of Math, Science, and History:\n");
            MathMarks = int.Parse(Console.ReadLine());
            Science = int.Parse(Console.ReadLine());
            History = int.Parse(Console.ReadLine());

            Total = Calculate_Total_Marks();
            Avg = Calculate_Average_Marks();

            if (Avg >= 90)
            {
                Grade = 'A';
            }
            else if (Avg >= 75)
            {
                Grade = 'B';
            }
            else if (Avg >= 50)
            {
                Grade = 'C';
            }
            else
            {
                Grade = 'F';
            }

            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Age: {Age}");
            Console.WriteLine($"Total Marks: {Total}");
            Console.WriteLine($"Average: {Avg}");
            Console.WriteLine($"Grade: {Grade}");
        }
    }

    class Question_2
    {
        public void Run()
        {
            string[] Inputs = new string[4];

            Console.Write("Enter a valid integer (e.g., 42): ");
            Inputs[0] = Console.ReadLine();

            Console.Write("Enter a decimal number (e.g., 42.7): ");
            Inputs[1] = Console.ReadLine();

            Console.Write("Press Enter for an empty value: ");
            Inputs[2] = Console.ReadLine();

            Console.Write("Enter a non-numeric string (e.g., abc): ");
            Inputs[3] = Console.ReadLine();

            Console.WriteLine();
            Console.WriteLine("Input Value       | Convert.ToInt32     | int.Parse         | int.TryParse");
            Console.WriteLine(new string('-', 75));

            foreach (var Input in Inputs)
            {
                string ConvertResult;
                string ParseResult;
                string TryParseResult;


                try
                {
                    int ConvertedValue = Convert.ToInt32(Input);
                    ConvertResult = ConvertedValue.ToString();
                }
                catch (Exception)
                {
                    ConvertResult = "Error";
                }


                try
                {
                    int ParsedValue = int.Parse(Input);
                    ParseResult = ParsedValue.ToString();
                }
                catch (Exception)
                {
                    ParseResult = "Error";
                }

                bool IsSuccess = int.TryParse(Input, out int TryParsedValue);
                TryParseResult = $"{IsSuccess}, {TryParsedValue}";

                Console.WriteLine($"{PadValue(Input)} | {PadValue(ConvertResult)} | {PadValue(ParseResult)} | {TryParseResult}");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        static string PadValue(string Value)
        {
            if (Value == null)
                Value = "null";
            if (Value == "")
                Value = "\"\"";
            return Value.PadRight(18);
        }
    }

    class Question_3
    {
        public void Run()
        {
            Console.WriteLine("Enter your age");
            int Age = int.Parse(Console.ReadLine());

            Console.WriteLine("\nEnter your weight in kilograms");
            int Weight = int.Parse(Console.ReadLine());

            if (Age >= 18 && Weight < 90)
            {
                Console.WriteLine("You are allowed to go skydiving");
            }
            else
            {
                Console.WriteLine("You are not allowed to go skydiving");
            }
        }
    }

    class Question_4
    {
        public void Run()
        {
            Console.WriteLine("Enter your income");
            double Income = double.Parse(Console.ReadLine());

            Console.WriteLine("Enter your credit score");
            int CreditScore = int.Parse(Console.ReadLine());

            if (Income >= 50000 && CreditScore >= 700)
            {
                Console.WriteLine("You are eligible for a loan");
            }
            else if (Income >= 25000 && CreditScore >= 650)
            {
                Console.WriteLine("Eligible, but may face higher interest rates");
            }
            else
            {
                Console.WriteLine("You are not eligible for a loan");
            }
        }
    }

    class Question_5
    {
        public void Run()
        {
            Console.WriteLine("Enter the word");
            string Word = Console.ReadLine();
            string Converted = "";

            foreach (char c in Word)
            {
                if (char.IsUpper(c))
                    Converted += char.ToLower(c);
                else if (char.IsLower(c))
                    Converted += char.ToUpper(c);
                else
                    Converted += c;
            }

            Console.WriteLine("Output : "+ Converted);
        }
    }

    class Solution
    {
        public static void Main(string[] args)    
    {
            Question_1 Q1 = new Question_1();
            Question_2 Q2 = new Question_2();
            Question_3 Q3 = new Question_3();
            Question_4 Q4 = new Question_4();
            Question_5 Q5 = new Question_5();
            

            Q5.Run();
            Console.ReadKey();
        }
    }
}
