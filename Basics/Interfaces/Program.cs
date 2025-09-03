namespace Interfaces
{
    interface Ishape
    {
        double GetArea();
        void DisplayShapeName();
    }

    class Circle : Ishape
    {
        double Radius;
        public Circle(double Radius) { 
             this.Radius= Radius; 
        }
        public double GetArea()
        {
            return 3.141 * Radius * Radius;
        }
        public void DisplayShapeName() {
            Console.WriteLine($"The shape name is : {this.GetType().Name}");
        }
    }

    internal class Program {
        public static void Main(string[] args)
        {
            Ishape Is = new Circle(10);
            Console.WriteLine(Is.GetArea());
            Is.DisplayShapeName();
            Console.ReadLine();
        }
    }

}