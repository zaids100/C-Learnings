namespace LambdaExpression
{
    class Program
    {
        public static void Main(string[] args)
        {
            //A lambda expression is basically a short-hand way of writing an anonymous method (a function without a name).
            // It’s often used when you need to pass a piece of code (like a function) as a parameter.
            // Lambda expressions are very useful when you need to pass a function as a parameter to another function.

            Func<int, int> square = (x) => x * x;
            Console.WriteLine(square(5));

            Func<int, int, int> add = (a, b) => a + b;
            Console.WriteLine(add(5, 10));

            Func<string> greet = () => "Zaid Shaikh!"; // lambda expression with no parameters
            Console.WriteLine(greet());

            Func<int, int, int> multiply = (a, b) => // lamda expression with statement block
            {
                int result = a * b;
                return result;
            };

            Console.WriteLine(multiply(3, 4)); 
        }
    }

}