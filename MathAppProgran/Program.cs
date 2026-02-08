// See https://aka.ms/new-console-template for more information
using System;
namespace MathApp
{
    class MathProgram
    {
        static void Main(string[] args)
        {
            double a = 6;
            double math1 = Math.Pow(a, 3);
            Console.WriteLine(math1);

            double b = 6;
            double math2 = Math.Sqrt(b);
            Console.WriteLine(math2);

            double c = -5;
            double math3 = Math.Abs(c); 
            Console.WriteLine(math3);

            double d = 5.5;
            double math4 = Math.Round(d);
            Console.WriteLine(math4);

            double e = 5.1;
            double math5 = Math.Ceiling(a);
            Console.WriteLine(math5);
        }
    }
}