namespace Practice
{
    abstract class Animal
    {
        public string Name { get; set; }
        public Animal(string name)
        {
            this.Name = name;
        }
        public abstract void MakeSound();
    }

    // class Dog : Animal
    // {
    //     public Dog(string name) : base(name) { }

    //     public override void MakeSound()
    //     {
    //         Console.WriteLine($"{Name} says: Woof Woof");
    //     }
    // }

    interface IAnimal
    {
        string Name { get; set; }
        int Age { get; set; }

        void MakeSound();
        void Eat();
    }

    class Cat : IAnimal
    {
        public string? Name { get; set; }
        public int Age { get; set; }

        public void MakeSound()
        {
            Console.WriteLine($"{Name} says: Meow Meow");
        }

        public void Eat()
        {
            Console.WriteLine($"{Name} is eating.");
        }
    }

    class Dog : IAnimal
    {
        public string? Name { get; set; }
        public int Age { get; set; }

        public void MakeSound()
        {
            Console.WriteLine($"{Name} says: Woof Woof");
        }

        public void Eat()
        {
            Console.WriteLine($"{Name} is eating.");
        }
    }

    class Student
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public int DeptId { get; set; }
    }

    class Department
    {
        public int Id { get; set; }
        public string? DeptName { get; set; }
    }

    internal class Program
    {
        public static void Main(string[] args)
        {
            // IAnimal cat = new Cat();
            // cat.Name = "Tom";
            // cat.Age = 3;
            // cat.MakeSound();
            // cat.Eat();

            // IAnimal dog = new Dog();
            // dog.Name = "Max";
            // dog.Age = 5;
            // dog.MakeSound();
            // dog.Eat();

            // List<Student> students = new List<Student>
            // {
            //     new Student { Name = "Alice", Age = 20, RollNumber = 101, Department = "Computer Science", GPA = 3.8 },
            //     new Student { Name = "Bob", Age = 22, RollNumber = 102, Department = "Mathematics", GPA = 3.5 },
            //     new Student { Name = "Charlie", Age = 21, RollNumber = 103, Department = "Physics", GPA = 3.9 },
            //     new Student { Name = "David", Age = 23, RollNumber = 104, Department = "Chemistry", GPA = 3.6 },
            //     new Student { Name = "Eve", Age = 20, RollNumber = 105, Department = "Computer Science", GPA = 3.7 }
            // };

            // var highGpaStudents = students.Where((s) =>
            // {
            //     return s.GPA > 3.5;
            // }).ToList();

            // foreach (var st in highGpaStudents)
            // {
            //     Console.WriteLine($"Name: {st.Name}, Age: {st.Age}, Roll Number: {st.RollNumber}, Department: {st.Department}, GPA: {st.GPA}");
            // }

            // var groupedByDepartment = students.GroupBy(s => s.Department);
            // foreach (var group in groupedByDepartment)
            // {
            //     Console.WriteLine($"Department: {group.Key} :" + string.Join(", ", group.Select(s => s.Name)));
            // }

            var students = new List<Student>
            {
                new Student { Id = 1, Name = "Alice", DeptId = 1 },
                new Student { Id = 2, Name = "Bob", DeptId = 2 },
                new Student { Id = 3, Name = "Charlie", DeptId = 1 }
            };

            var departments = new List<Department>
            {
                new Department { Id = 1, DeptName = "Computer Science" },
                new Department { Id = 2, DeptName = "Mathematics" }
            };

            var departmentWiseStudent = students.Join(
                departments,
                students => students.DeptId,
                departments => departments.Id,
                (student, department) => new
                {
                    StudentName = student.Name,
                    DepartmentName = department.DeptName
                }
            ).ToList();
            
            foreach (var student in departmentWiseStudent)
            {
                Console.WriteLine($"Student Name: {student.StudentName}, Department Name: {student.DepartmentName}");
            }
        }
    }
}