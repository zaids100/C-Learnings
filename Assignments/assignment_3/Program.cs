namespace assignment_3
{
    public class Game
    {
        public string Name { get; set; }
        public int MaxPlayers { get; set; }

        public Game(string name, int maxPlayers)
        {
            Name = name;
            MaxPlayers = maxPlayers;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Maximum number of players for {Name} is {MaxPlayers}");
        }
    }

    public class TimedGame : Game
    {
        public int TimeLimit { get; set; }

        public TimedGame(string name, int maxPlayers, int timeLimit)
            : base(name, maxPlayers)
        {
            TimeLimit = timeLimit;
        }

        public void DisplayTimeLimit()
        {
            Console.WriteLine($"Time Limit for {Name} is {TimeLimit} minutes");
        }
    }
    internal class Program
    {
        public static void Main()
        {
            //Console.Write("Enter the maximum number of products to store in inventory: ");
            //int MaxCapacity = Convert.ToInt32(Console.ReadLine());
            //Product[] Products = new Product[MaxCapacity];
            //int itr = 0;
            //bool exit = false;

            //while (!exit)
            //{
            //    Console.WriteLine("\n--- Inventory Menu ---");
            //    Console.WriteLine("1. Add Product");
            //    Console.WriteLine("2. Update Product");
            //    Console.WriteLine("3. View All Products");
            //    Console.WriteLine("0. Exit");
            //    Console.Write("Enter your choice: ");
            //    int choice = Convert.ToInt32(Console.ReadLine());

            //    switch (choice)
            //    {
            //        case 1:
            //            if (itr == MaxCapacity)
            //            {
            //                Console.WriteLine("Inventory is full!");
            //            }
            //            else
            //            {
            //                Console.Write("Enter Product Name: ");
            //                string Pname = Console.ReadLine();

            //                Console.Write("Enter Product Price: ");
            //                decimal Pprice = Convert.ToDecimal(Console.ReadLine());

            //                Console.Write("Enter Product Quantity: ");
            //                int Pqnty = Convert.ToInt32(Console.ReadLine());

            //                Products[itr++] = new Product(Pname, Pprice, Pqnty);
            //                Console.WriteLine("Product added successfully!");
            //            }
            //            break;

            //        case 2: // Update Product
            //            Console.Write("Enter the product index to update (0 to " + (itr - 1) + "): ");
            //            int index = Convert.ToInt32(Console.ReadLine());

            //            if (index >= 0 && index < itr)
            //            {
            //                Console.Write("Enter New Product Name: ");
            //                Products[index].ProductName = Console.ReadLine();

            //                Console.Write("Enter New Product Price: ");
            //                Products[index].ProductPrice = Convert.ToDecimal(Console.ReadLine());

            //                Console.Write("Enter New Product Quantity: ");
            //                Products[index].ProductQuantity = Convert.ToInt32(Console.ReadLine());

            //                Console.WriteLine("Product updated successfully!");
            //            }
            //            else
            //            {
            //                Console.WriteLine("Invalid product index!");
            //            }
            //            break;

            //        case 3: // View All Products
            //            if (itr == 0)
            //            {
            //                Console.WriteLine("No products in inventory.");
            //            }
            //            else
            //            {
            //                Console.WriteLine("\n--- Product List ---");
            //                for (int i = 0; i < itr; i++)
            //                {
            //                    Console.Write($"{i}: ");
            //                    Products[i].DisplayProductInfo(i);
            //                }
            //            }
            //            break;

            //        case 0: // Exit
            //            exit = true;
            //            Console.WriteLine("Exiting inventory system...");
            //            break;

            //        default:
            //            Console.WriteLine("Invalid choice. Please try again.");
            //            break;
            //    }
            //}
            // Take user input
            //Console.Write("Enter Student Name: ");
            //string name = Console.ReadLine();

            //Console.Write("Enter Student Age: ");
            //int age = int.Parse(Console.ReadLine());

            //Console.Write("Enter Student Grade: ");
            //string grade = Console.ReadLine();

            //// Create Student object
            //Student student = new Student(name, age, grade);

            //// Display information
            //student.PrintStudentInfo();
            //Account acc = new Account("123456", "John Doe", 5000m);

            //acc.DisplayAccountInfo();
            //acc.Deposit(1000m);
            //acc.Withdraw(2000m);
            //acc.Withdraw(5000m); 
            //acc.Deposit(-50m);   
            //acc.DisplayAccountInfo();

            // First game (no time limit)
            Console.WriteLine("Enter a game");
            string game1Name = Console.ReadLine();
            Console.WriteLine("Enter the maximum number of players");
            int game1Players = int.Parse(Console.ReadLine());

            Game game1 = new Game(game1Name, game1Players);

            Console.WriteLine("Enter a game that has time limit");
            string game2Name = Console.ReadLine();
            Console.WriteLine("Enter the maximum number of players");
            int game2Players = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter the time limit in minutes");
            int game2Time = int.Parse(Console.ReadLine());

            TimedGame game2 = new TimedGame(game2Name, game2Players, game2Time);

            
            game1.DisplayInfo();
            game2.DisplayInfo();
            game2.DisplayTimeLimit();

            Console.ReadLine();
        }
    }
}