// using System;
// using System.Collections.Generic;
// using System.Linq;

// namespace assignment_6
// {
//     class Student
//     {
//         public int RollNo { get; set; }
//         public string Name { get; set; }
//         public string Department { get; set; }
//         public double Marks { get; set; }
//     }

//     internal class Program
//     {
//         public static void Main(string[] args)
//         {
//             var stList = new List<Student>
//             {
//                 new Student { RollNo = 1, Name = "Zaid", Department = "Computer Science", Marks = 85.5 },
//                 new Student { RollNo = 2, Name = "Azara", Department = "Electronics", Marks = 90.5 },
//                 new Student { RollNo = 3, Name = "Rohan", Department = "Mechanical", Marks = 80.0 },
//                 new Student { RollNo = 4, Name = "Ganga", Department = "Mechanical", Marks = 79.8 },
//                 new Student { RollNo = 5, Name = "Virendra", Department = "Electronics", Marks = 65.5 },
//                 new Student { RollNo = 6, Name = "Dinesh", Department = "Computer Science", Marks = 85.5 }
//             };

//             Console.WriteLine("Students Who Scored More Than 80");
//             var studentsAccordingToMarks = stList.Where(s => s.Marks > 80).ToList();
//             studentsAccordingToMarks.ForEach(s =>
//             {
//                 Console.WriteLine($"Roll No: {s.RollNo}, Name: {s.Name}, Department: {s.Department}, Marks: {s.Marks}");
//             });

//             Console.WriteLine("\nStudents Whose Name Starts With A");
//             var studentsNamesStartWithA = stList
//                 .Where(s => s.Name.StartsWith("A", StringComparison.OrdinalIgnoreCase))
//                 .ToList();
//             studentsNamesStartWithA.ForEach(s =>
//             {
//                 Console.WriteLine($"Roll No: {s.RollNo}, Name: {s.Name}, Department: {s.Department}, Marks: {s.Marks}");
//             });

//             Console.WriteLine("\nStudents Grouped by Department");
//             var studentsGroupedByDept = stList.GroupBy(s => s.Department).ToList();
//             foreach (var group in studentsGroupedByDept)
//             {
//                 Console.WriteLine($"\nDepartment: {group.Key}");
//                 foreach (var s in group)
//                 {
//                     Console.WriteLine($"Roll No: {s.RollNo}, Name: {s.Name}, Marks: {s.Marks}");
//                 }
//             }
//         }
//     }
// }

namespace assignment_6
{
    // class Customer
    // {
    //     public int CustomerId { get; set; }
    //     public string Name { get; set; }
    //     public string City { get; set; }
    // }

    // class Order
    // {
    //     public int OrderId { get; set; }
    //     public int CustomerId { get; set; }
    //     public double Amount { get; set; }
    // }

    // internal class Program
    // {
    //     static void Main(string[] args)
    //     {
    //         // Sample Customers
    //         var customers = new List<Customer>
    //         {
    //             new Customer { CustomerId = 1, Name = "Alice", City = "New York" },
    //             new Customer { CustomerId = 2, Name = "Bob", City = "Chicago" },
    //             new Customer { CustomerId = 3, Name = "Charlie", City = "Los Angeles" }
    //         };

    //         // Sample Orders
    //         var orders = new List<Order>
    //         {
    //             new Order { OrderId = 101, CustomerId = 1, Amount = 250.0 },
    //             new Order { OrderId = 102, CustomerId = 1, Amount = 300.0 },
    //             new Order { OrderId = 103, CustomerId = 2, Amount = 150.0 },
    //             new Order { OrderId = 104, CustomerId = 3, Amount = 400.0 },
    //             new Order { OrderId = 105, CustomerId = 3, Amount = 200.0 }
    //         };

    //         // 1. Join Customer with Order and display CustomerName, OrderAmount
    //         Console.WriteLine("1. Customer and Orders:");
    //         var customerOrders = customers.Join(
    //             orders,
    //             c => c.CustomerId,
    //             o => o.CustomerId,
    //             (c, o) => new { c.Name, o.Amount }
    //         );

    //         foreach (var co in customerOrders)
    //         {
    //             Console.WriteLine($"Customer: {co.Name}, Order Amount: {co.Amount}");
    //         }

    //         // 2. Group orders by Customer and display total order amount per customer
    //         Console.WriteLine("\n2. Total Order Amount per Customer:");
    //         var totalAmountPerCustomer = orders
    //             .GroupBy(o => o.CustomerId)
    //             .Select(g => new
    //             {
    //                 CustomerId = g.Key,
    //                 TotalAmount = g.Sum(o => o.Amount)
    //             })
    //             .Join(customers, g => g.CustomerId, c => c.CustomerId, (g, c) => new
    //             {
    //                 c.Name,
    //                 g.TotalAmount
    //             });

    //         foreach (var item in totalAmountPerCustomer)
    //         {
    //             Console.WriteLine($"Customer: {item.Name}, Total Amount: {item.TotalAmount}");
    //         }

    //         // 3. Count number of orders per Customer
    //         Console.WriteLine("\n3. Number of Orders per Customer:");
    //         var orderCountPerCustomer = orders
    //             .GroupBy(o => o.CustomerId)
    //             .Select(g => new
    //             {
    //                 CustomerId = g.Key,
    //                 OrderCount = g.Count()
    //             })
    //             .Join(customers, g => g.CustomerId, c => c.CustomerId, (g, c) => new
    //             {
    //                 c.Name,
    //                 g.OrderCount
    //             });

    //         foreach (var item in orderCountPerCustomer)
    //         {
    //             Console.WriteLine($"Customer: {item.Name}, Number of Orders: {item.OrderCount}");
    //         }

    //         // 4. List customers ordered by total amount spent (descending)
    //         Console.WriteLine("\n4. Customers Ordered by Total Amount Spent (Descending):");
    //         var customersBySpending = totalAmountPerCustomer
    //             .OrderByDescending(c => c.TotalAmount);

    //         foreach (var item in customersBySpending)
    //         {
    //             Console.WriteLine($"Customer: {item.Name}, Total Spent: {item.TotalAmount}");
    //         }
    //     }
    // }
    class Movie
    {
        public int MovieId { get; set; }
        public string Title { get; set; }
        public string Genre { get; set; }
    }

    class Actor
    {
        public int ActorId { get; set; }
        public string ActorName { get; set; }
        public int MovieId { get; set; }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            // Sample Movies
            var movies = new List<Movie>
            {
                new Movie { MovieId = 1, Title = "Inception", Genre = "Sci-Fi" },
                new Movie { MovieId = 2, Title = "Titanic", Genre = "Romance" },
                new Movie { MovieId = 3, Title = "The Dark Knight", Genre = "Action" }
            };

            // Sample Actors
            var actors = new List<Actor>
            {
                new Actor { ActorId = 1, ActorName = "Leonardo DiCaprio", MovieId = 1 },
                new Actor { ActorId = 2, ActorName = "Joseph Gordon-Levitt", MovieId = 1 },
                new Actor { ActorId = 3, ActorName = "Kate Winslet", MovieId = 2 },
                new Actor { ActorId = 4, ActorName = "Leonardo DiCaprio", MovieId = 2 },
                new Actor { ActorId = 5, ActorName = "Christian Bale", MovieId = 3 },
                new Actor { ActorId = 6, ActorName = "Heath Ledger", MovieId = 3 }
            };

            // 1. Join Actor with Movie and display ActorName, MovieTitle
            Console.WriteLine("1. Actor and their Movies:");
            var actorMovies = actors.Join(
                movies,
                a => a.MovieId,
                m => m.MovieId,
                (a, m) => new { a.ActorName, m.Title }
            );

            foreach (var am in actorMovies)
            {
                Console.WriteLine($"Actor: {am.ActorName}, Movie: {am.Title}");
            }

            // 2. Count how many actors acted in each Movie
            Console.WriteLine("\n2. Number of Actors in Each Movie:");
            var actorCountPerMovie = actors
                .GroupBy(a => a.MovieId)
                .Select(g => new
                {
                    MovieId = g.Key,
                    ActorCount = g.Count()
                })
                .Join(movies, g => g.MovieId, m => m.MovieId, (g, m) => new
                {
                    m.Title,
                    g.ActorCount
                });

            foreach (var item in actorCountPerMovie)
            {
                Console.WriteLine($"Movie: {item.Title}, Number of Actors: {item.ActorCount}");
            }

            // 3. Group actors by Movie and display names
            Console.WriteLine("\n3. Actors Grouped by Movie:");
            var actorsGroupedByMovie = movies.GroupJoin(
                actors,
                m => m.MovieId,
                a => a.MovieId,
                (m, group) => new
                {
                    m.Title,
                    ActorNames = group.Select(a => a.ActorName).ToList()
                });

            foreach (var group in actorsGroupedByMovie)
            {
                Console.WriteLine($"\nMovie: {group.Title}");
                foreach (var actor in group.ActorNames)
                {
                    Console.WriteLine($" - {actor}");
                }
            }

            // 4. List movies ordered by Title alphabetically
            Console.WriteLine("\n4. Movies Ordered by Title:");
            var moviesByTitle = movies.OrderBy(m => m.Title);

            foreach (var movie in moviesByTitle)
            {
                Console.WriteLine($"Movie: {movie.Title}, Genre: {movie.Genre}");
            }
        }
    }
}

/*

*/

