using System;

namespace MethodOverloading
{
    internal class Program
    {
        string EmpName;
        int EmpId;

        public Program()
        {
            this.EmpName = "Default Employee";
            this.EmpId = 0;
        }

        public Program(string? EmpName)
        {
            this.EmpName = EmpName;
            this.EmpId = 0;
        }

        public Program(int EmpId)
        {
            this.EmpName = "Default Employee";
            this.EmpId = EmpId;
        }

        public Program(string? EmpName, int EmpId)
        {
            this.EmpName = EmpName;
            this.EmpId = EmpId;
        }

        public void Display()
        {
            Console.WriteLine($"Employee Name: {EmpName}, Employee Id: {EmpId}");
        }

        public static void Main(string[] args)
        {
            Program p1 = new Program();
            Program p2 = new Program("John Doe");
            Program p3 = new Program(101);
            Program p4 = new Program("Jane Smith", 102);

            p1.Display();
            p2.Display();
            p3.Display();
            p4.Display();

            Console.ReadLine();

        }
    }
}
