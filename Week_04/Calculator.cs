using System;

namespace Week_04
{
    internal class Calculator
    {
        // Prints a welcome message
        public void PrintWelcome()
        {
            Console.WriteLine("Welcome to the calculator");
        }

        // Adds two integers
        public int Add(int num1, int num2)
        {
            return num1 + num2;
        }

        // Multiplies two integers (second parameter has a default value)
        public int Multiply(int num1, int num2 = 1)
        {
            return num1 * num2;
        }
    }
}
