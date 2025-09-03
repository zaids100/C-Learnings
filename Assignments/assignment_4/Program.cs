using System;
using System.Collections;
using System.Globalization;
namespace assignement_4
{
    public class PlayerBO
    {
        private List<int> oversList = new List<int>();

        public void AddOversDetails(int oversBowled)
        {
            oversList.Add(oversBowled);
        }

        public int GetNoOfBallsBowled()
        {
            int totalOvers = 0;
            foreach (int overs in oversList)
            {
                totalOvers += overs;
            }
            return totalOvers * 6;
        }
    }
    public class Product
    {
        private string _productName;
        private string _serialNumber;
        private DateTime _purchaseDate;
        private double _cost;

        // Constructor
        public Product(string productName, string serialNumber, DateTime purchaseDate, double cost)
        {
            _productName = productName;
            _serialNumber = serialNumber;
            _purchaseDate = purchaseDate;
            _cost = cost;
        }

        public override string ToString()
        {
            return String.Format(
                "{0,-15}{1,-15}{2,-15}{3,-15}",
                _productName,
                _serialNumber,
                _purchaseDate.ToString("dd-MM-yyyy"),
                _cost
            );
        }
    }
    class Program
    {

        static Dictionary<string, DateTime> flights = new Dictionary<string, DateTime>
    {
        { "AR456", DateTime.Today.AddHours(18) },
        { "XY123", DateTime.Today.AddHours(22).AddMinutes(15) },
        { "QW789", DateTime.Today.AddHours(8).AddMinutes(45) }
    };

        public static void Main()
        {
            // ArrayList products = new ArrayList();


            // products.Add(new Product("HairTrimmer", "HT123", DateTime.ParseExact("10-02-2017", "dd-MM-yyyy", CultureInfo.InvariantCulture), 800));
            // products.Add(new Product("Steel Box", "SB231", DateTime.ParseExact("11-04-2018", "dd-MM-yyyy", CultureInfo.InvariantCulture), 250));
            // products.Add(new Product("Rope", "RP240", DateTime.ParseExact("13-05-2019", "dd-MM-yyyy", CultureInfo.InvariantCulture), 100));


            // Console.WriteLine(String.Format("{0,-15}{1,-15}{2,-15}{3,-15}",
            //     "Product Name", "Serial Number", "Purchase Date", "Purchase Cost"));


            // foreach (Product p in products)
            // {
            //     Console.WriteLine(p);
            // }
            // PlayerBO player = new PlayerBO();

            // Console.WriteLine("Enter the number of overs");
            // int overs = int.Parse(Console.ReadLine());

            // player.AddOversDetails(overs);

            // Console.WriteLine($"Balls Bowled : {player.GetNoOfBallsBowled()}");

            var GroupMembers = new List<string>();
            int cnt = 3;
            while (cnt-- > 0)
            {
                Console.Write("Group Name : ");
                string GroupName = Console.ReadLine();
                Console.Write("Enter Group Member Name : ");
                string MemberName = Console.ReadLine();

                GroupMembers.Add(MemberName);
            }
            foreach(var str in GroupMembers)
            {
                Console.WriteLine(str);

            }


        }

        public static string FlightStatus(string flightNumber)
        {
            if (!flights.ContainsKey(flightNumber))
            {
                return "Flight not found.";
            }

            DateTime currentTime = DateTime.Now;
            DateTime departureTime = flights[flightNumber];

            if (currentTime > departureTime)
            {
                return "Flight Already Left";
            }

            TimeSpan timeLeft = departureTime - currentTime;
            return $"Time To Flight {timeLeft}";
        }
    }

}