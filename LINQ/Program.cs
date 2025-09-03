namespace LINQ
{
    class Student
    { 
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string City { get; set; }
    }
    class Program
    {
        public static void Main(string[] args)
        {
            // List<int> numbers = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            // // Query Syntax
            // var evenNumbers = from number in numbers
            //                   where number % 2 == 0
            //                   select number;

            // evenNumbers.ToList().ForEach((num) =>
            // {
            //     Console.WriteLine("Even Number: " + num);
            // });

            // // Method Syntax
            // var oddNumbers = numbers.Where((n)=>n%2!=0);

            // // oddNumbers.Add(12);

            // oddNumbers.ToList().ForEach((num) =>
            // {
            //     Console.WriteLine("Odd Number: " + num);
            // });



            // // chaining of methods

            // var nums = numbers.Where(n => n % 2 == 0).Select(n => n * 2).ToList();
            // nums.ForEach(num => Console.WriteLine(num));

            List<Student> students = new List<Student>()
            {
                new Student() { Id = 1, Name = "Alice", Age = 20, City = "New York" },
                new Student() { Id = 2, Name = "Bob", Age = 22, City = "Los Angeles" },
                new Student() { Id = 3, Name = "Charlie", Age = 23, City = "Chicago" },
                new Student() { Id = 4, Name = "David", Age = 21, City = "New York" },
                new Student() { Id = 5, Name = "Eve", Age = 22, City = "Los Angeles" }
            };

            var s=students.GroupBy(s => s.Age).ToList();

            s.ForEach(g =>
            {
                Console.WriteLine(g.Key + " : " + string.Join(", ",g.Select(s => s.Name)));
            });
            
    //         students.Sort((s1,s2)=> {
    //             return s2.Age.CompareTo(s1.Age)==0?s1.Name.CompareTo(s2.Name):s2.Age.CompareTo(s1.Age);
    //    });

    //         students.ForEach(s=>Console.WriteLine(s.Age+"  "+s.Name+" "+s.City)); 

            Console.ReadLine();
        }

    }

}