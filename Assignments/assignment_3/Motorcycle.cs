class Motorcycle : Vehicle {
    public Motorcycle(string Make, string Model, int Year) : base(Make, Model, Year) { }
    public override void GetInfo()
    {
        base.GetInfo();
        Console.WriteLine($"Make : {this.Make}");
        Console.WriteLine($"Model : {this.Model}");
        Console.WriteLine($"Year : {this.Year}");
    }
}