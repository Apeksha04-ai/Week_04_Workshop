using System;
using System.Runtime.InteropServices;
using Week4_Workshop;

namespace Week_04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //-----------------------------------------
            // TASK 1: Class, Object & Fields
            //-----------------------------------------
            Student.SchoolName = "Jupiter English School";

            Student s1 = new Student
            {
                Name = "Hari",
                Grade = "A",
                Age = 20
            };

            Student s2 = new Student
            {
                Name = "Ram",
                Grade = "B",
                Age = 21
            };

            Console.WriteLine("\n--- Task 1 Output ---\n");

            Console.WriteLine("Name: {0}, Grade: {1}, Age: {2}", s1.Name, s1.Grade, s1.Age);
            Console.WriteLine("Name: {0}, Grade: {1}, Age: {2}", s2.Name, s2.Grade, s2.Age);
            Console.WriteLine("School: " + Student.SchoolName);


            //-----------------------------------------
            // TASK 2: Methods and Return Types
            //-----------------------------------------
            Calculator calc = new Calculator();

            Console.WriteLine("\n---Task 2 output  ---\n");

            // Print welcome message
            calc.PrintWelcome();

            // Using Add()
            int sum = calc.Add(10, 5);
            Console.WriteLine("Add(10, 5) = " + sum);

            // Using Multiply() with and without optional parameter
            int product = calc.Multiply(7, 3);
            int productWithDefault = calc.Multiply(7);

           

            Console.WriteLine("Multiplication = " + product);
            Console.WriteLine("Multiplication with optional parameter = " + productWithDefault);


            //-----------------------------------------
            //   TASK 3: Parameter Types
            //-----------------------------------------
            ParameterDemo demo = new ParameterDemo();

            // REF parameter
            int number = 5;
            Console.WriteLine("\n--- Task 3 output ---\n");
            Console.WriteLine("Before Increase(ref number): " + number);
            demo.Increase(ref number);
            Console.WriteLine("After Increase(ref number): " + number);

            // OUT parameter
            demo.GetFullName(out string fullname);
            Console.WriteLine("GetFullName(out fullname) returned: " + fullname);

            // PARAMS parameter
            int total = demo.SumAll(1, 2, 3, 4, 5);
            Console.WriteLine("SumAll(1, 2, 3, 4, 5) = " + total);

            //-----------------------------------------
            //   TASK 4: Constructors
            //-----------------------------------------

            // creating object using default constructor


            Console.WriteLine("\n--- Task  4 output ---\n"); 
            Player player1 = new Player(); // Default constructor prints its message

            Console.WriteLine("Player 1 - playerName: {0}, level: {1}, health: {2}",
                player1.playerName ?? "(null)", player1.level, player1.health);

            // creating object using parameterized constructor and printing fields
            Player player2 = new Player("Apeksha Neupane", 10, 95);
            Console.WriteLine("Player 2 - playerName: {0}, level: {1}, health: {2}",
                player2.playerName, player2.level, player2.health);

            //-----------------------------------------
            //   TASK 5: DayType (enum) input
            //-----------------------------------------
            Console.WriteLine("\n--- Task 5: Day Type ---\n");
            Console.Write("Enter the day: ");
            string? dayInput = Console.ReadLine()?.Trim();

            if (!string.IsNullOrEmpty(dayInput))
            {
                string lower = dayInput.ToLowerInvariant();
                DayType type = (lower == "friday" || lower == "saturday") ? DayType.Weekend : DayType.Weekday;
                Console.WriteLine("It is: " + (type == DayType.Weekend ? "Weekend" : "Weekday"));
            }
            else
            {
                Console.WriteLine("No day entered.");
            }

            //-----------------------------------------
            //   TASK 6: Record Book usage
            //-----------------------------------------
            Console.WriteLine("\n--- Task 6: Record ---\n");

            // creating a Book object and assigning values
            Book book1 = new Book("The Alchemist", "Paulo Coelho", 500);

            // creating another object using with-expression to change title and price
            Book book2 = book1 with { title = "The Love Hypothesis", price = 450 };

            // printing the value of the first object
            Console.WriteLine("First book: " + book1);

            // deconstructing the second object into three variables and print them
            var (title, author, price) = book2;
            Console.WriteLine("Second book deconstructed -> Title: {0}, Author: {1}, Price: {2}", title, author, price);

            Debugging.RunDebugDemo(); 

        }
    }
}
