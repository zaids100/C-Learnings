class Vehicle
{
    public string Make, Model;
    public int Year;

    public Vehicle(string Make, string Model, int Year)
    {
        this.Make = Make;
        this.Model = Model;
        this.Year = Year;
    }

    public Vehicle(string Make, string Model)
    {
        this.Make = Make;
        this.Model = Model;
        this.Year = 0;
    }

    public virtual void GetInfo() {
        Console.WriteLine("-------------------Vehicle Information--------------------");
    }
}
