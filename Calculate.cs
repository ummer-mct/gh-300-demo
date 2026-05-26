using System;

namespace CalculateProj
{
    public class Calculator
    {
        /// <summary>
        /// Adds two numbers and returns the result
        /// </summary>
        public static double Add(double num1, double num2)
        {
            return num1 + num2;
        }

        /// <summary>
        /// Subtracts the second number from the first and returns the result
        /// </summary>
        public static double Subtract(double num1, double num2)
        {
            return num1 - num2;
        }

        /// <summary>
        /// Multiplies three numbers and returns the result
        /// </summary>
        public static double Multiply(double num1, double num2, double num3)
        {
            return num1 * num2 * num3;
        }

        public static double Divide(double num1, double num2)
        {
            if (num2 == 0)
            {
                throw new DivideByZeroException("Cannot divide by zero.");
            }
            return num1 / num2;
        }
    }
}
