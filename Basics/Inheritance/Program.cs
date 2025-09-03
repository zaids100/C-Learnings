using System;

namespace Inheritance
{
    internal class Department
    {
        string DeptName;
        int DeptId;

        public Department(string? DeptName, int DeptId)
        {
            this.DeptName = DeptName;
            this.DeptId = DeptId;
        }

        public virtual void Display()
        {
            Console.WriteLine($"Department Name: {DeptName}\nDepartment Id: {DeptId}");
        }
    }

    internal class Manager : Department
    {
        string ManagerName;
        int ManagerId;

        public Manager(string? ManagerName, int ManagerId, string? DeptName, int DeptId)
            : base(DeptName, DeptId)
        {
            this.ManagerName = ManagerName;
            this.ManagerId = ManagerId;
        }

        public override void Display()
        {
            base.Display();
            Console.WriteLine($"Manager Name: {ManagerName} Manager Id: {ManagerId}");
        }
    }

    internal class Employee : Manager
    {
        string EmpName;
        int EmpId;

        public Employee(string? ManagerName, int ManagerId, string? DeptName, int DeptId, string? EmpName, int EmpId)
            : base(ManagerName, ManagerId, DeptName, DeptId)
        {
            this.EmpName = EmpName;
            this.EmpId = EmpId;
        }

        public override void Display()
        {
            base.Display();
            Console.WriteLine($"Employee Name: {EmpName} Employee Id: {EmpId}");
        }
    }

    class Program
    {
        public static void Main(string[] args)
        {
            Employee emp = new Employee(
                "Alice Johnson",       
                201,                   
                "Product Engineering", 
                101,                   
                "Bob Smith",           
                301                 
            );

            emp.Display();

            Console.ReadLine();
        }
    }
}
