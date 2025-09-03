using System.IO;
using System.Text.Json;
namespace FileHandling
{
    class User
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Email { get; set; }
        public User(string name, int age, string email)
        {
            Name = name;
            Age = age;
            Email = email;
        }
    }
    internal class Program
    {
        public static void Main(string[] args)
        {
            // string text = File.ReadAllText("temp.txt"); //Read all text directly from the file
            // Console.WriteLine(text);

            // using (StreamReader reader = new StreamReader("temp.txt"))
            // {
            //     string line;
            //     while ((line = reader.ReadLine()) != null)
            //     {
            //         Console.WriteLine(line);
            //     }
            // }

            var users = new List<User>();
            users.Add(new User("Alice", 30, "alice@example.com"));
            users.Add(new User("Bob", 25, "bob@example.com"));
            users.Add(new User("Charlie", 35, "charlie@example.com"));

            FileStream fs = new FileStream("logs.txt",FileMode.OpenOrCreate);

            using (StreamWriter wr = new StreamWriter(fs))
            {
                // serialize the user object 
                foreach (User usr in users)
                {
                    wr.WriteLine(JsonSerializer.Serialize(usr));
                }
                Console.WriteLine("Logs Inserted Successfully");
            }
        }

    }

}