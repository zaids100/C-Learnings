namespace Generics
{
    //Generic Class
    class Pair<T1, T2>
    {
        public T1 First { get; set; }
        public T2 Second { get; set; }

    }
      
    class Program
    {
        //Generic Method
        public static void Swap<T>(T num1,T num2)
        {
            T temp= num1;
            num1 = num2;
            num2 = temp;
        }
        public static void Main(string[] args)
        {
            // var P = new Pair<string, int>
            // {
            //     First = "Zaid",
            //     Second = 1
            // };

            // Console.WriteLine(P.First);
            // Console.WriteLine(P.Second);
            Swap(1,2);
        }

    }

    
}