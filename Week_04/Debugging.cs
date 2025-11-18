using System;

namespace Week_04
{
    internal class Debugging
    {
      
        public static void RunDebugDemo()
        {
            Console.WriteLine("--- Debugging: Percentage Calculation ---\n");

            // taking marks input (integer) using TryParse
            Console.Write("Enter marks (integer): ");
            string? marksInput = Console.ReadLine();

            if (!int.TryParse(marksInput, out int marks))
            {
                Console.WriteLine("Invalid marks input.");
                return;
            }

            // taking total input (integer) using TryParse
            Console.Write("Enter total (integer): ");
            string? totalInput = Console.ReadLine();

            if (!int.TryParse(totalInput, out int total) || total == 0)
            {
                Console.WriteLine("Invalid total input.");
                return;
            }

            Console.WriteLine("\n-- Before Calculation --");
            Console.WriteLine($"marks = {marks}, total = {total}");

            // wrong calculation (integer division happens here)
            double wrongPercentage = marks / total * 100;

            // correct calculation (forcing floating-point division)
            double correctPercentage = (double)marks / total * 100;

            Console.WriteLine("\n-- After Calculation --");
            Console.WriteLine("Incorrect result (integer division): " + wrongPercentage);
            Console.WriteLine("Correct result (floating-point division): " + correctPercentage);

            Console.WriteLine("\nExplanation:");
            Console.WriteLine("• The wrong output appears because marks/total is done as integer division.");
            Console.WriteLine("• It cuts off the decimal part, so the percentage becomes wrong.");
            Console.WriteLine("• To fix it, one of the values must be converted to double before dividing.");
        }
    }
}
 