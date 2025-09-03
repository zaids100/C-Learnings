using System.Text.Json;
namespace Serialization_Deserialization
{
    class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }

        public Person(string Name, int Age)
        {
            this.Name = Name;
            this.Age = Age;
        }
    
        public void DisplayInfo()
        {
            Console.WriteLine($"Name: {Name}, Age: {Age}");
        }
    }
    internal class Program
    {
        public static void Main(string[] args)
        {
            // serialization is the process of converting an object into a format that can be easily stored or transmitted, and deserialization is the reverse process of converting that format back into an object.
            // In C#, serialization can be done using various methods such as binary serialization, XML serialization, and JSON serialization.
            // Binary serialization is the process of converting an object into a binary format, which can be stored in a file or transmitted over a network.
            // XML serialization is the process of converting an object into an XML format, which can be easily read and understood by humans and machines.
            // JSON serialization is the process of converting an object into a JSON format, which is widely used for data interchange between web applications and servers.
            Person p = new("Zaid", 25);
            // Seriralize the object using JSON serialization
            string jsonString = JsonSerializer.Serialize(p);
            Console.WriteLine("Serialized JSON: " + jsonString);

            // Deserialize the JSON string back into a Person object
            Person deserializedPerson = JsonSerializer.Deserialize<Person>(jsonString);
            Console.WriteLine($"Name : {deserializedPerson.Name}, Age : {deserializedPerson.Age}");
            
            

        }

    }
}