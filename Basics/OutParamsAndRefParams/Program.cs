namespace OutParamsAndRefParams {
    internal class Program {

        public static int GetRemainderAndQuotient(int numr,int deno,out int rem)
        {
            rem = numr % deno;
            return numr / deno;
        }

        public static void Main(string[]args) {
            int rem;
            int quot=GetRemainderAndQuotient(3, 2,out rem);
            Console.WriteLine($"Quotient is  : {quot} and Remainder is : {rem}");
            Console.ReadLine();
        }
    }

}