namespace GetterSetter
{
    internal class Program
    {
        int _EmpAge;
        public int EmpAge
        {
            get
            {
                return _EmpAge;
            }
            set
            {
                if (value < 18)
                {
                    Console.WriteLine("Age should be greater than or equal to 18");
                    return;
                }
                _EmpAge=value;
            }
        }

        public static void Main(string[] args)
        {
            Program p = new Program();
            p.EmpAge = 19;
            Console.WriteLine($"Employee Age : {p._EmpAge}");
            Console.ReadLine();
        }

    }


}