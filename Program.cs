using System;
using CalculateProj;

class Program
{
    static void Main()
    {
        double a = 10;
        double b = 5;
        double c = 2;

        Console.WriteLine("Calculator Demo");
        Console.WriteLine("================");
        Console.WriteLine($"Add: {a} + {b} = {Calculator.Add(a, b)}");
        Console.WriteLine($"Subtract: {a} - {b} = {Calculator.Subtract(a, b)}");
        Console.WriteLine($"Multiply: {a} * {b} * {c} = {Calculator.Multiply(a, b, c)}");
    }
}
