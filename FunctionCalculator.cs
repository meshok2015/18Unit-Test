using System;

namespace Variant4App
{
    public class FunctionCalculator
    {
        public static double Calculate(double a, double b, double c, double x)
        {
            if (a < 0 && x == 0) 
            {
                return -a * x - c;
            }
            else if (c < 0 && x != 0) 
            {
                if (c == 0) // защита от деления на ноль
                    throw new DivideByZeroException("Знаменатель равен нулю");

                return (x - a) / -c;
            }
            else
            {
                if (c - a == 0)
                    throw new DivideByZeroException("Знаменатель равен нулю");

                return b * x / (c - a);
            }
        }

        public static void Main(string[] args)
        {

            double result = FunctionCalculator.Calculate(2, 3, -4, 5);
            Console.WriteLine($"Результат: {result}");
        }
    }
}
