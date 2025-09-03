namespace AbstractClasses
{

    internal abstract class Shape
    {
        // abstract method should not be implemented 
        public abstract double GetArea(); // abstract methods should be over-ridden in the derived class

        public void ShapeName()
        { // regular method
            Console.WriteLine($"The Name of the shape is : {this.GetType().Name}");
        }
    }

    internal class Square : Shape
    {
        public double Side;
        public Square(double Side)
        {
            this.Side = Side;
        }

        public override double GetArea() {
            return Side * Side;
        }
    }

    internal class Circle : Shape
    {
        public double Radius;
        public Circle(double Radius) { 
            this.Radius= Radius;
        }
        public override double GetArea()
        {
            return 3.141 * Radius * Radius;
        }
    }

    internal class Program {
        public static void Main(string[] args)
        {
            Square Sq = new Square(6);
            Console.WriteLine(Sq.GetArea());
            Sq.ShapeName();
            Console.ReadLine();
        }
    }
}