using System;
using System.IO;
namespace ExceptionHandling;
class Program
{
    static void Main()
    {
        try
        {
            Console.WriteLine("Enter a number:");
            int num1 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter another number:");
            int num2 = Convert.ToInt32(Console.ReadLine());

            int result = num1 / num2; 
            Console.WriteLine($"Result: {result}");

        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine("Error: You tried to divide by zero!");
            Console.WriteLine($"Details: {ex.Message}");
        }
        catch (FormatException ex)
        {
            Console.WriteLine("Error: You did not enter a valid number!");
            Console.WriteLine($"Details: {ex.Message}");
        }
        catch (IOException ex)
        {
            Console.WriteLine("File error occurred!");
            Console.WriteLine($"Details: {ex.Message}");
        }
        catch (Exception ex) 
        {
            Console.WriteLine("An unexpected error occurred.");
            Console.WriteLine($"Details: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("Program has finished exception handling (finally block).");
        }

        Console.WriteLine("Program continues running...");
    }
}
