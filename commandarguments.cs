using System;
using System.Linq; 

namespace Command_Assignments
{
    internal class Program
    {
        static void Main(string[] args)
        {
          
            if (args.Length == 0)
            {
                Console.WriteLine("No numbers provided.");
                Console.WriteLine("Usage: dotnet run -- 10 20 30 40");
                return;
            }

            try
            {
               
                var numbers = args.Select(double.Parse).ToList();

               
                int count = numbers.Count;
                double sum = numbers.Sum();
                double avg = numbers.Average();
                double max = numbers.Max();
                double min = numbers.Min();

               
                Console.WriteLine("--- Results ---");
                Console.WriteLine($"Count:   {count}");
                Console.WriteLine($"Sum:     {sum}");
                Console.WriteLine($"Average: {avg:F2}"); // F2 rounds to 2 decimal places
                Console.WriteLine($"Max:     {max}");
                Console.WriteLine($"Min:     {min}");
                Console.WriteLine("---------------");
            }
            catch (FormatException)
            {

                Console.WriteLine("Error: Please ensure all arguments are valid numbers.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An unexpected error occurred: {ex.Message}");
            }
        }
    }
}
