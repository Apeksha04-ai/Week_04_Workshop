using System;

namespace Week_04
{
    internal class ParameterDemo
    {
        // Increases the provided number by 10 using ref
        public void Increase(ref int number)
        {
            number += 10;
        }

        // Assigns a full name to the out parameter
        public void GetFullName(out string fullName)
        {
            fullName = "Apeksha Neupane";
        }

        // Returns the sum of all numbers passed using params
        public int SumAll(params int[] numbers)
        {
            int sum = 0;

            foreach (int n in numbers)
            {
                sum += n;
            }

            return sum;
        }
    }
}
