namespace Handson_20_08_25
{

    class Solution
    {
        public void Run()
        {
            
            Func<int, int, int> add = (a, b) => a + b;
            Console.WriteLine("Func Example (Add): " + add(5, 3)); // 8

           
            Predicate<int> isEven = n => n % 2 == 0;

            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6 };
            List<int> evenNumbers = numbers.FindAll(isEven);
            Console.WriteLine("Predicate Example (Even Numbers): " + string.Join(", ", evenNumbers));

            Action<string> greet = name => Console.WriteLine("Hello, " + name + "!");
            greet("Alice");
            greet("Bob");
            
            Action sayHi = () => Console.WriteLine("Hi there!");
            sayHi();
        }
    }

    public delegate bool NumberFilter(int number);

    class Program
    {
        static List<int> FilterNumbers(List<int> numbers, NumberFilter filter)
        {
            List<int> result = new List<int>();
            foreach (var n in numbers)
            {
                if (filter(n))
                {
                    result.Add(n);
                }
            }
            return result;
        }

        static bool IsEven(int n) => n % 2 == 0;
        static bool IsOdd(int n) => n % 2 != 0;
        static bool GreaterThanFive(int n) => n > 5;

        static void Main(string[] args)
        {
            var numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            var evens = FilterNumbers(numbers, IsEven);
            Console.WriteLine("Even numbers: " + string.Join(", ", evens));

            var odds = FilterNumbers(numbers, IsOdd);
            Console.WriteLine("Odd numbers: " + string.Join(", ", odds));

            var greaterThanFive = FilterNumbers(numbers, GreaterThanFive);
            Console.WriteLine("Greater than 5: " + string.Join(", ", greaterThanFive));

        }
    }
}